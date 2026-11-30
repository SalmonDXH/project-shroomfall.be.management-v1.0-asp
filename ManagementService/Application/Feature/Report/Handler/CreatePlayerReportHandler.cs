using Application.Feature.Abstraction;
using Application.Feature.Report.Command;
using Application.Interface.GrpcClient;
using Application.Interface.Repository;
using Application.Interface.Repository.Base;
using Application.Interface.Utility;
using Domain.DomainException;
using Domain.ModerationDomain;
using ResponseCode;

namespace Application.Feature.Report.Handler
{
    public class CreatePlayerReportHandler : IHandler<CreatePlayerReportCommand, long>
    {
        #region Attributes
        public const int MaxImageBytes = 8 * 1024 * 1024; // under Discord's 10 MB upload limit
        private const int MaxPendingReportsPerReporter = 3; // keeps one player from flooding the moderator channel

        private readonly IUnitOfWork uow;
        private readonly IPlayerGrpcClient playerGrpcClient;
        private readonly IReportNotifier reportNotifier;
        #endregion

        #region Properties
        #endregion

        public CreatePlayerReportHandler(
            IUnitOfWork uow,
            IPlayerGrpcClient playerGrpcClient,
            IReportNotifier reportNotifier)
        {
            this.uow = uow;
            this.playerGrpcClient = playerGrpcClient;
            this.reportNotifier = reportNotifier;
        }

        #region Methods
        public async Task<long> Handle(
            CreatePlayerReportCommand command)
        {
            // Validate screenshot
            if (command.Image == null || command.Image.Length == 0)
                throw new BadRequest(
                    ApplicationCode.ReportHandlerCode.ImageMissing,
                    $"Report from user '{command.ReporterUserID}' rejected. A captured image is required.");

            if (command.Image.Length > MaxImageBytes)
                throw new BadRequest(
                    ApplicationCode.ReportHandlerCode.ImageTooLarge,
                    $"Report from user '{command.ReporterUserID}' rejected. Image must be at most {MaxImageBytes} bytes. Size: {command.Image.Length}");

            var extension = DetectImageExtension(command.Image)
                ?? throw new BadRequest(
                    ApplicationCode.ReportHandlerCode.ImageTypeInvalid,
                    $"Report from user '{command.ReporterUserID}' rejected. Image must be PNG, JPEG or WebP.");

            // Resolve the target's owner in the game service, never from the client
            var targetUserId = await playerGrpcClient.GetPlayerOwnerAsync(command.TargetPlayerInstanceID)
                ?? throw new NotFound(
                    ApplicationCode.ReportHandlerCode.TargetPlayerNotFound,
                    $"Report from user '{command.ReporterUserID}' rejected. Player instance '{command.TargetPlayerInstanceID}' is not an online player.");

            if (targetUserId == command.ReporterUserID)
                throw new BadRequest(
                    ApplicationCode.ReportHandlerCode.TargetIsReporter,
                    $"Report from user '{command.ReporterUserID}' rejected. Players cannot report themselves.");

            var userRepo = uow.GetRepository<IUserRepository>();
            var reporter = await userRepo.GetByIdAsync(command.ReporterUserID)
                ?? throw new NotFound(
                    ApplicationCode.ReportHandlerCode.ReporterNotFound,
                    $"Report rejected. Reporter user '{command.ReporterUserID}' was not found.");

            var target = await userRepo.GetByIdAsync(targetUserId)
                ?? throw new NotFound(
                    ApplicationCode.ReportHandlerCode.TargetUserNotFound,
                    $"Report from user '{command.ReporterUserID}' rejected. Target user '{targetUserId}' was not found.");

            var reportRepo = uow.GetRepository<IPlayerReportRepository>();
            if (await reportRepo.CountPendingByReporterAsync(reporter.ID) >= MaxPendingReportsPerReporter)
                throw new BadRequest(
                    ApplicationCode.ReportHandlerCode.TooManyPendingReports,
                    $"Report from user '{reporter.ID}' rejected. Wait until your {MaxPendingReportsPerReporter} open reports are reviewed.");

            // Persist first, so the Discord post can show the report ID moderators resolve with
            var report = new PlayerReport(
                reporter.ID,
                target.ID,
                command.TargetPlayerInstanceID,
                command.Description);

            await reportRepo.AddAsync(report);
            await uow.SaveChangesAsync();

            var messageId = await reportNotifier.PostReportAsync(
                report,
                reporter.Name,
                target.Name,
                command.Image,
                $"report-{report.ID}.{extension}");

            report.AttachDiscordMessage(messageId);
            await uow.SaveChangesAsync();

            return report.ID;
        }

        // Checks the file signature, not the client-supplied content type
        private static string? DetectImageExtension(
            byte[] image)
        {
            if (image.Length >= 8 && image[0] == 0x89 && image[1] == 0x50 && image[2] == 0x4E && image[3] == 0x47)
                return "png";
            if (image.Length >= 3 && image[0] == 0xFF && image[1] == 0xD8 && image[2] == 0xFF)
                return "jpg";
            if (image.Length >= 12
                && image[0] == 'R' && image[1] == 'I' && image[2] == 'F' && image[3] == 'F'
                && image[8] == 'W' && image[9] == 'E' && image[10] == 'B' && image[11] == 'P')
                return "webp";
            return null;
        }
        #endregion
    }
}
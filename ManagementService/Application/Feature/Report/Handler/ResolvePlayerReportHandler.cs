using Application.Feature.Abstraction;
using Application.Feature.Report.Command;
using Application.Interface.GrpcClient;
using Application.Interface.Repository;
using Application.Interface.Repository.Base;
using Application.Interface.Utility;
using Domain.DomainException;
using Microsoft.Extensions.Logging;
using ResponseCode;

namespace Application.Feature.Report.Handler
{
    public class ResolvePlayerReportHandler : IHandler<ResolvePlayerReportCommand>
    {
        #region Attributes
        private readonly IUnitOfWork uow;
        private readonly IEmailService emailService;
        private readonly IPlayerGrpcClient playerGrpcClient;
        private readonly ILogger<ResolvePlayerReportHandler> logger;
        #endregion

        #region Properties
        #endregion

        public ResolvePlayerReportHandler(
            IUnitOfWork uow,
            IEmailService emailService,
            IPlayerGrpcClient playerGrpcClient,
            ILogger<ResolvePlayerReportHandler> logger)
        {
            this.uow = uow;
            this.emailService = emailService;
            this.playerGrpcClient = playerGrpcClient;
            this.logger = logger;
        }

        #region Methods
        public async Task Handle(
            ResolvePlayerReportCommand command)
        {
            var reportRepo = uow.GetRepository<IPlayerReportRepository>();
            var report = await reportRepo.GetByIdAsync(command.ReportID)
                ?? throw new NotFound(
                    ApplicationCode.ReportHandlerCode.ReportNotFound,
                    $"Report '{command.ReportID}' was not found.");

            var userRepo = uow.GetRepository<IUserRepository>();
            var target = await userRepo.GetByIdAsync(report.TargetUserID)
                ?? throw new NotFound(
                    ApplicationCode.ReportHandlerCode.TargetUserNotFound,
                    $"Report '{report.ID}' cannot be resolved. Target user '{report.TargetUserID}' was not found.");
            var reporter = await userRepo.GetByIdAsync(report.ReporterUserID);

            // Apply resolution (throws when the report was already resolved)
            report.Resolve(command.IsBan, command.ModeratorName, command.Note);
            if (command.IsBan)
                target.Deactivate(report.ResolutionNote);

            await uow.SaveChangesAsync();

            // Kick after the save: a game service failure must not undo the ban
            if (command.IsBan)
            {
                try
                {
                    await playerGrpcClient.KickPlayerAsync(target.ID, report.ResolutionNote ?? string.Empty);
                }
                catch (Exception ex)
                {
                    logger.LogWarning(ex, "Report {ReportId}: kicking user {UserId} from the game failed.", report.ID, target.ID);
                }
            }

            // Emails go out after the save: a mail failure must not undo the ban
            if (command.IsBan)
                await TrySendAsync(target.Email, report.ID, email =>
                    emailService.SendAccountStatusAsync(email, target.Name, false, report.ResolutionNote));

            if (reporter != null)
                await TrySendAsync(reporter.Email, report.ID, email =>
                    emailService.SendReportResultAsync(email, reporter.Name, command.IsBan, report.ResolutionNote));
        }

        private async Task TrySendAsync(
            string? email,
            long reportId,
            Func<string, Task> send)
        {
            if (string.IsNullOrWhiteSpace(email))
                return;

            try
            {
                await send(email);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Report {ReportId}: result email to {Email} failed.", reportId, email);
            }
        }
        #endregion
    }
}
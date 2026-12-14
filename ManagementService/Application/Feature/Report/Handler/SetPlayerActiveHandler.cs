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
    public class SetPlayerActiveHandler : IHandler<SetPlayerActiveCommand>
    {
        #region Attributes
        private readonly IUnitOfWork uow;
        private readonly IEmailService emailService;
        private readonly IPlayerGrpcClient playerGrpcClient;
        private readonly ILogger<SetPlayerActiveHandler> logger;
        #endregion

        #region Properties
        #endregion

        public SetPlayerActiveHandler(
            IUnitOfWork uow,
            IEmailService emailService,
            IPlayerGrpcClient playerGrpcClient,
            ILogger<SetPlayerActiveHandler> logger)
        {
            this.uow = uow;
            this.emailService = emailService;
            this.playerGrpcClient = playerGrpcClient;
            this.logger = logger;
        }

        #region Methods
        public async Task Handle(
            SetPlayerActiveCommand command)
        {
            if (command.ActorUserID != null && command.ActorUserID == command.UserID)
                throw new BadRequest(
                    ApplicationCode.IdentityHandlerCode.ManageUserSelfChange,
                    "You cannot change your own account status.");

            var userRepo = uow.GetRepository<IUserRepository>();
            var target = await userRepo.GetByIdAsync(command.UserID)
                ?? throw new NotFound(
                    ApplicationCode.ReportHandlerCode.TargetUserNotFound,
                    $"Cannot change status. User '{command.UserID}' was not found.");

            if (command.IsActive)
                target.Activate();
            else
                target.Deactivate(command.Note);

            await uow.SaveChangesAsync();
            logger.LogInformation("User {UserId} set active={IsActive} by moderator {Moderator}.", target.ID, command.IsActive, command.ModeratorName);

            // Kick and email after the save: a failure here must not undo the status change
            if (!command.IsActive)
            {
                try
                {
                    await playerGrpcClient.KickPlayerAsync(target.ID, target.DeactivationReason ?? string.Empty);
                }
                catch (Exception ex)
                {
                    logger.LogWarning(ex, "Kicking user {UserId} from the game failed.", target.ID);
                }
            }

            if (!string.IsNullOrWhiteSpace(target.Email))
            {
                try
                {
                    await emailService.SendAccountStatusAsync(target.Email, target.Name, command.IsActive, command.IsActive ? command.Note : target.DeactivationReason);
                }
                catch (Exception ex)
                {
                    logger.LogWarning(ex, "Account status email to {Email} failed.", target.Email);
                }
            }
        }
        #endregion
    }
}
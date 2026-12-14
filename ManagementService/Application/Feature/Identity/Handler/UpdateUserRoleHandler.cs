using Application.Feature.Abstraction;
using Application.Feature.Identity.Command;
using Application.Interface.Repository;
using Application.Interface.Repository.Base;
using Domain.DomainException;
using ResponseCode;

namespace Application.Feature.Identity.Handler
{
    public class UpdateUserRoleHandler : IHandler<UpdateUserRoleCommand>
    {
        #region Attributes
        private readonly IUnitOfWork uow;
        #endregion

        #region Properties
        #endregion

        public UpdateUserRoleHandler(
            IUnitOfWork uow)
        {
            this.uow = uow;
        }

        #region Methods
        public async Task Handle(
            UpdateUserRoleCommand command)
        {
            // An admin cannot demote themself and lock everyone out
            if (command.AdminID == command.UserID)
                throw new BadRequest(
                    ApplicationCode.IdentityHandlerCode.ManageUserSelfChange,
                    "You cannot change your own role.");

            // Resolve repository
            var userRepo = uow.GetRepository<IUserRepository>();

            // Validate existence
            var user = await userRepo.GetByIdAsync(command.UserID);
            if (user == null)
                throw new NotFound(
                    ApplicationCode.IdentityHandlerCode.ManageUserNotFound,
                    $"User with user ID: {command.UserID} was not found");

            // Apply domain - Change role
            user.ChangeRole(command.Role);

            // Apply persistence
            await uow.SaveChangesAsync();
        }
        #endregion
    }
}

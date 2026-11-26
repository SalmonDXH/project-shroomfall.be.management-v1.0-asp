using Application.Feature.Abstraction;
using Application.Feature.Design.Command;
using Application.Interface.Repository;
using Application.Interface.Repository.Base;
using Domain.DomainException;
using ResponseCode;

namespace Application.Feature.Design.Handler
{
    public class DeleteCurrencyBundleDefinitionHandler : IHandler<DeleteCurrencyBundleDefinitionCommand>
    {
        #region Attributes
        private readonly IUnitOfWork uow;
        #endregion

        #region Properties
        #endregion

        public DeleteCurrencyBundleDefinitionHandler(
            IUnitOfWork uow)
        {
            this.uow = uow;
        }

        #region Methods
        public async Task Handle(
            DeleteCurrencyBundleDefinitionCommand command)
        {
            // Validate bundle existence
            var repo = uow.GetRepository<ICurrencyBundleDefinitionRepository>();
            if (await repo.GetByIdAsync(command.ID) == null)
                throw new NotFound(
                    ApplicationCode.DesignHandlerCode.CurrencyBundleDefinitionNotFound,
                    $"Currency bundle '{command.ID}' was not found.");

            // Apply persistence
            await repo.DeleteAsync(command.ID);
            await uow.SaveChangesAsync();
        }
        #endregion
    }
}
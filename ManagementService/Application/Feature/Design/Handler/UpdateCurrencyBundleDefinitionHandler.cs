using Application.Feature.Abstraction;
using Application.Feature.Design.Command;
using Application.Interface.Repository;
using Application.Interface.Repository.Base;
using Domain.DomainException;
using ResponseCode;

namespace Application.Feature.Design.Handler
{
    public class UpdateCurrencyBundleDefinitionHandler : IHandler<UpdateCurrencyBundleDefinitionCommand>
    {
        #region Attributes
        private readonly IUnitOfWork uow;
        #endregion

        #region Properties
        #endregion

        public UpdateCurrencyBundleDefinitionHandler(
            IUnitOfWork uow)
        {
            this.uow = uow;
        }

        #region Methods
        public async Task Handle(
            UpdateCurrencyBundleDefinitionCommand command)
        {
            var dto = command.DTO;

            // Validate bundle existence
            var repo = uow.GetRepository<ICurrencyBundleDefinitionRepository>();
            var bundle = await repo.GetByIdAsync(command.ID);
            if (bundle == null)
                throw new NotFound(
                    ApplicationCode.DesignHandlerCode.CurrencyBundleDefinitionNotFound,
                    $"Currency bundle '{command.ID}' was not found.");

            // Apply domain
            bundle.UpdateFields(dto.Name, dto.Amount, dto.Price, dto.Type, dto.ExpiredAt);

            // Apply persistence
            await uow.SaveChangesAsync();
        }
        #endregion
    }
}
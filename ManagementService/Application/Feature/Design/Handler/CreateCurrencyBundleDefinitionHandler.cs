using Application.Feature.Abstraction;
using Application.Feature.Design.Command;
using Application.Interface.Repository;
using Application.Interface.Repository.Base;
using Domain.MetaDomain;

namespace Application.Feature.Design.Handler
{
    public class CreateCurrencyBundleDefinitionHandler : IHandler<CreateCurrencyBundleDefinitionCommand>
    {
        #region Attributes
        private readonly IUnitOfWork uow;
        #endregion

        #region Properties
        #endregion

        public CreateCurrencyBundleDefinitionHandler(
            IUnitOfWork uow)
        {
            this.uow = uow;
        }

        #region Methods
        public async Task Handle(
            CreateCurrencyBundleDefinitionCommand command)
        {
            var dto = command.DTO;
            var repo = uow.GetRepository<ICurrencyBundleDefinitionRepository>();

            // Apply domain
            var bundle = new CurrencyBundleDefinition(
                dto.Name,
                dto.Amount,
                dto.Price,
                dto.Type,
                dto.ExpiredAt);

            // Apply persistence
            await repo.AddAsync(bundle);
            await uow.SaveChangesAsync();
        }
        #endregion
    }
}
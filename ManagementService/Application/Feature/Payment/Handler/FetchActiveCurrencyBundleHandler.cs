using Application.Feature.Abstraction;
using Application.Feature.Payment.Command;
using Application.Interface.Repository;
using Application.Interface.Repository.Base;
using AutoMapper;
using Contract.DTO.Definition.MetaDomain;

namespace Application.Feature.Payment.Handler
{
    public class FetchActiveCurrencyBundleHandler : IHandler<FetchActiveCurrencyBundleCommand, List<CurrencyBundleDefinitionDTO>>
    {
        #region Attributes
        private readonly IUnitOfWork uow;
        private readonly IMapper mapper;
        #endregion

        #region Properties
        #endregion

        public FetchActiveCurrencyBundleHandler(
            IUnitOfWork uow,
            IMapper mapper)
        {
            this.uow = uow;
            this.mapper = mapper;
        }

        #region Methods
        public async Task<List<CurrencyBundleDefinitionDTO>> Handle(
            FetchActiveCurrencyBundleCommand command)
        {
            var repo = uow.GetRepository<ICurrencyBundleDefinitionRepository>();
            var entities = await repo.GetActiveAsync(DateTime.UtcNow);

            return mapper.Map<List<CurrencyBundleDefinitionDTO>>(entities);
        }
        #endregion
    }
}
using Application.Feature.Abstraction;
using Application.Feature.Design.Command;
using Application.Interface.Repository;
using Application.Interface.Repository.Base;
using AutoMapper;
using Contract.DTO.Definition.MetaDomain;

namespace Application.Feature.Design.Handler
{
    public class FetchCurrencyBundleDefinitionHandler : IHandler<FetchCurrencyBundleDefinitionCommand, List<CurrencyBundleDefinitionDTO>>
    {
        #region Attributes
        private readonly IUnitOfWork uow;
        private readonly IMapper mapper;
        #endregion

        #region Properties
        #endregion

        public FetchCurrencyBundleDefinitionHandler(
            IUnitOfWork uow,
            IMapper mapper)
        {
            this.uow = uow;
            this.mapper = mapper;
        }

        #region Methods
        public async Task<List<CurrencyBundleDefinitionDTO>> Handle(
            FetchCurrencyBundleDefinitionCommand command)
        {
            var repo = uow.GetRepository<ICurrencyBundleDefinitionRepository>();
            var entities = await repo.GetAllAsync();

            return mapper.Map<List<CurrencyBundleDefinitionDTO>>(entities.OrderBy(x => x.Price));
        }
        #endregion
    }
}
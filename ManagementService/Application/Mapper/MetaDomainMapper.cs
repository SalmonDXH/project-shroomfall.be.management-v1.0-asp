using AutoMapper;
using Contract.DTO.Definition.MetaDomain;
using Domain.MetaDomain;

namespace Application.Mapper
{
    public class MetaDomainMapper : Profile
    {
        #region Attributes
        #endregion

        #region Properties
        #endregion

        public MetaDomainMapper()
        {
            // Currency Bundle
            CreateMap<CurrencyBundleDefinition, CurrencyBundleDefinitionDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ID));

            // Effect
            CreateMap<EffectPresentationDefinition, EffectPresentationDefinitionDTO>();
            CreateMap<EffectDefinition, EffectDefinitionDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ID));

            // Item
            CreateMap<ConsumableConfig, ConsumableConfigDTO>();
            CreateMap<EquippableConfig, EquippableConfigDTO>();
            CreateMap<PlaceableConfig, PlaceableConfigDTO>();
            CreateMap<RangedConfig, RangedConfigDTO>();
            CreateMap<MeleeConfig, MeleeConfigDTO>();
            CreateMap<TradingConfig, TradingConfigDTO>();
            CreateMap<UpgradeConfig, UpgradeConfigDTO>();
            CreateMap<UpgradeStep, UpgradeStepDTO>();
            CreateMap<UpgradeMaterial, RequiredMaterialDTO>();
            CreateMap<CostConfig, CostConfigDTO>();
            CreateMap<RequiredMaterial, RequiredMaterialDTO>();
            CreateMap<ItemPresentationDefinition, ItemPresentationDefinitionDTO>();
            CreateMap<ItemDefinition, ItemDefinitionDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ID));
        }

        #region Methods
        #endregion
    }
}
using AutoMapper;
using Contract.DTO.Definition.WorldDomain;
using Domain.WorldDomain;

namespace Application.Mapper
{
    public class WorldDomainMapper : Profile
    {
        #region Attributes
        #endregion

        #region Properties
        #endregion

        public WorldDomainMapper()
        {
            // Room
            CreateMap<EntitySpawnRule, EntitySpawnRuleDTO>();
            CreateMap<Cell, CellDTO>();
            CreateMap<RoomPresentationDefinition, RoomPresentationDefinitionDTO>();
            CreateMap<RoomDefinition, RoomDefinitionDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ID));

            // Run
            CreateMap<RunDefinition, RunDefinitionDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ID));
            CreateMap<RunLevel, RunLevelDTO>();
            CreateMap<RunDefinition, RunDefinitionDetailDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ID))
                .ForMember(dest => dest.Levels, opt => opt.MapFrom(src => src.Levels.OrderBy(l => l.LevelNumber)));
        }

        #region Methods
        #endregion
    }
}
using Application.Feature.Abstraction;
using Application.Feature.Design.Command;
using Application.Interface.Repository;
using Application.Interface.Repository.Base;
using AutoMapper;
using Contract.DTO.Abstraction;
using Contract.DTO.Definition.WorldDomain;

namespace Application.Feature.Design.Handler
{
    public class FetchRunDefinitionHandler : IHandler<FetchRunDefinitionCommand, PagedResponseDTO<RunDefinitionDetailDTO>>
    {
        #region Attributes
        private readonly IUnitOfWork uow;
        private readonly IMapper mapper;
        #endregion

        #region Properties
        #endregion

        public FetchRunDefinitionHandler(
            IUnitOfWork uow,
            IMapper mapper)
        {
            this.uow = uow;
            this.mapper = mapper;
        }

        #region Methods
        public async Task<PagedResponseDTO<RunDefinitionDetailDTO>> Handle(
            FetchRunDefinitionCommand command)
        {
            var queries = command.Queries;

            // Enforce safe boundaries defaults
            int pageNumber = queries.PageNumber < 1 ? 1 : queries.PageNumber;
            int pageSize = queries.PageSize < 1 ? 10 : queries.PageSize;

            // Retrieve run definitions with their levels and paging
            var runRepo = uow.GetRepository<IRunDefinitionRepository>();
            var (entities, totalCount) = await runRepo.GetPagedDefinitionsAsync(
                queries?.SearchTerm,
                pageNumber,
                pageSize);

            // Map to result
            var dtos = mapper.Map<List<RunDefinitionDetailDTO>>(entities);
            return new PagedResponseDTO<RunDefinitionDetailDTO>(
                dtos,
                totalCount,
                pageNumber,
                pageSize);
        }
        #endregion
    }
}
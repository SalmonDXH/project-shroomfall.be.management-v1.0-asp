using Application.Interface.Repository.Base;
using Domain.WorldDomain;

namespace Application.Interface.Repository
{
    public interface IRunDefinitionRepository : IGenericRepository<RunDefinition>, IRepository
    {
        Task<(IEnumerable<RunDefinition> Items, int TotalCount)> GetPagedDefinitionsAsync(
            string? searchTerm,
            int pageNumber,
            int pageSize);
        Task ReplaceLevelsAsync(
            string runDefinitionId,
            IEnumerable<RunLevel> levels);
    }
}

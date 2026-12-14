using Application.Interface.Repository.Base;
using Domain.WorldDomain;

namespace Application.Interface.Repository
{
    public interface IRunDefinitionRepository : IGenericRepository<RunDefinition>, IRepository
    {
        Task ReplaceLevelsAsync(
            string runDefinitionId,
            IEnumerable<RunLevel> levels);
    }
}

using Application.Interface.Repository;
using Domain;
using Domain.WorldDomain;
using Infrastructure.Persistence;
using Infrastructure.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository
{
    public class RunDefinitionRepository : GenericRepository<RunDefinition>, IRunDefinitionRepository
    {
        #region Attributes
        #endregion

        #region Properties
        #endregion

        public RunDefinitionRepository(
            ManagementDBContext context) : base(context) { }

        #region Methods
        protected override IQueryable<RunDefinition> WithDetails(
            IQueryable<RunDefinition> query)
        {
            return query.Include(x => x.Levels);
        }

        public override async Task<IEnumerable<RunDefinition>> GetAllAsync()
        {
            return await dbSet
                .Include(x => x.Levels)
                .ToListAsync();
        }

        public async Task<(IEnumerable<RunDefinition> Items, int TotalCount)> GetPagedDefinitionsAsync(
            string? searchTerm,
            int pageNumber,
            int pageSize)
        {
            var query = dbSet.AsNoTracking().Include(x => x.Levels).AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim().ToLower();
                // Matches the run ID or any room one of its levels uses
                query = query.Where(x =>
                    x.ID.ToLower().Contains(term) ||
                    x.Levels.Any(l => l.RoomDefinitionID.ToLower().Contains(term)));
            }

            int totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(x => x.ID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task ReplaceLevelsAsync(
            string runDefinitionId,
            IEnumerable<RunLevel> levels)
        {
            await context.Set<RunLevel>()
                .Where(x => x.RunDefinitionID == runDefinitionId)
                .ExecuteDeleteAsync();

            await context.Set<RunLevel>().AddRangeAsync(levels);

            // The delete above skips the change tracker, so mark the release by hand
            context.Set<DefinitionChange>().Add(new DefinitionChange(DefinitionChange.Run, DefinitionChange.All));
        }
        #endregion
    }
}

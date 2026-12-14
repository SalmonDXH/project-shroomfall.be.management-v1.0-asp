using Application.Interface.Repository;
using Application.Interface.Repository.Base;
using Domain;
using Infrastructure.Persistence;
using Infrastructure.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository
{
    public class DefinitionChangeRepository : GenericRepository<DefinitionChange>, IDefinitionChangeRepository
    {
        #region Attributes
        #endregion

        #region Properties
        #endregion

        public DefinitionChangeRepository(
            ManagementDBContext context) : base(context) { }

        #region Methods
        public async Task<List<DefinitionChange>> GetPendingAsync()
        {
            return await dbSet
                .AsNoTracking()
                .OrderBy(x => x.ID)
                .ToListAsync();
        }

        public async Task DeleteUpToAsync(
            long lastId)
        {
            await dbSet
                .Where(x => x.ID <= lastId)
                .ExecuteDeleteAsync();
        }
        #endregion
    }
}
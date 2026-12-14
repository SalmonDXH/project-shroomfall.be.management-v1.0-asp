using Application.Interface.Repository;
using Domain.MetaDomain;
using Infrastructure.Persistence;
using Infrastructure.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository
{
    public class CurrencyBundleDefinitionRepository : GenericRepository<CurrencyBundleDefinition>, ICurrencyBundleDefinitionRepository
    {
        #region Attributes
        #endregion

        #region Properties
        #endregion

        public CurrencyBundleDefinitionRepository(
            ManagementDBContext context) : base(context) { }

        #region Methods
        public async Task<List<CurrencyBundleDefinition>> GetActiveAsync(
            DateTime now)
        {
            return await dbSet
                .AsNoTracking()
                .Where(x => x.ExpiredAt > now)
                .OrderBy(x => x.Price)
                .ToListAsync();
        }
        #endregion
    }
}
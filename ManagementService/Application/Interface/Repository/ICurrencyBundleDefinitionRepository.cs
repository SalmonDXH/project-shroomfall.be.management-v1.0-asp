using Application.Interface.Repository.Base;
using Domain.MetaDomain;

namespace Application.Interface.Repository
{
    public interface ICurrencyBundleDefinitionRepository : IGenericRepository<CurrencyBundleDefinition>, IRepository
    {
        Task<List<CurrencyBundleDefinition>> GetActiveAsync(
            DateTime now);
    }
}
using Application.Interface.Repository.Base;
using Domain;

namespace Application.Interface.Repository
{
    public interface IDefinitionChangeRepository : IGenericRepository<DefinitionChange>, IRepository
    {
        Task<List<DefinitionChange>> GetPendingAsync();

        Task DeleteUpToAsync(
            long lastId);
    }
}
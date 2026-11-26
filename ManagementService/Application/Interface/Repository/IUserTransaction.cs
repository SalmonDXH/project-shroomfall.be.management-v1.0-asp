using Application.Interface.Repository.Base;
using Domain.IdentityDomain;

namespace Application.Interface.Repository
{
    public interface IUserTransactionRepository : IGenericRepository<UserTransaction>, IRepository
    {
        Task<UserTransaction?> GetByOrderCodeAsync(
            long orderCode);
    }
}
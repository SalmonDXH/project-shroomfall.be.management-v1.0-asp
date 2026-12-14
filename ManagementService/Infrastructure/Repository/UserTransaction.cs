using Application.Interface.Repository;
using Domain.IdentityDomain;
using Infrastructure.Persistence;
using Infrastructure.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository
{
    public class UserTransactionRepository : GenericRepository<UserTransaction>, IUserTransactionRepository
    {
        #region Attributes
        #endregion

        #region Properties
        #endregion

        public UserTransactionRepository(
            ManagementDBContext context) : base(context) { }

        #region Methods
        public async Task<UserTransaction?> GetByOrderCodeAsync(
            long orderCode)
        {
            return await dbSet.FirstOrDefaultAsync(x => x.OrderCode == orderCode);
        }
        #endregion
    }
}
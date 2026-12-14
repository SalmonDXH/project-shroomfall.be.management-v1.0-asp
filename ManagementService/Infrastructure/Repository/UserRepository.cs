using Application.Interface.Repository;
using Contract.Enum.IdentityDomain;
using Domain.IdentityDomain;
using Infrastructure.Persistence;
using Infrastructure.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository.Relational
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        #region Attributes
        #endregion

        #region Properties
        #endregion

        public UserRepository(
            ManagementDBContext context) : base(context) { }

        #region Methods
        public async Task<User?> GetByEmailAsync(
            string email)
        {
            return await dbSet
                .FirstOrDefaultAsync(x => x.Email == email);
        }

        public async Task<User?> GetByGoogleIdAsync(
            string googleId)
        {
            return await dbSet
                .FirstOrDefaultAsync(x => x.GoogleID == googleId);
        }

        public async Task<User?> GetByRefreshTokenAsync(
            string refreshToken)
        {
            return await dbSet
                .FirstOrDefaultAsync(x => x.RefreshToken == refreshToken);
        }

        public async Task<(IEnumerable<User> Items, int TotalCount)> GetPagedUsersAsync(
            string? searchTerm,
            Role? role,
            bool? isActive,
            int pageNumber,
            int pageSize)
        {
            var query = dbSet.AsNoTracking().AsQueryable();

            if (role.HasValue)
                query = query.Where(x => x.Role == role.Value);

            if (isActive.HasValue)
                query = query.Where(x => x.IsActive == isActive.Value);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim().ToLower();
                query = query.Where(x =>
                    x.ID.ToLower().Contains(term) ||
                    x.Name.ToLower().Contains(term) ||
                    (x.Email != null && x.Email.ToLower().Contains(term)));
            }

            int totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }
        #endregion
    }
}
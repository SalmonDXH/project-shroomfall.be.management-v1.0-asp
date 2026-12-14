using Application.Interface.Repository.Base;
using Contract.Enum.IdentityDomain;
using Domain.IdentityDomain;

namespace Application.Interface.Repository
{
    public interface IUserRepository : IGenericRepository<User>, IRepository
    {
        Task<User?> GetByEmailAsync(
            string email);
        Task<User?> GetByGoogleIdAsync(
            string googleId);
        Task<User?> GetByRefreshTokenAsync(
            string refreshToken);
        Task<(IEnumerable<User> Items, int TotalCount)> GetPagedUsersAsync(
            string? searchTerm,
            Role? role,
            bool? isActive,
            int pageNumber,
            int pageSize);
    }
}
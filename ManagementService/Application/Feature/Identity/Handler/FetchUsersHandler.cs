using Application.Feature.Abstraction;
using Application.Feature.Identity.Command;
using Application.Interface.Repository;
using Application.Interface.Repository.Base;
using Contract.DTO.Abstraction;
using Contract.DTO.Feature.Identity.Response;

namespace Application.Feature.Identity.Handler
{
    public class FetchUsersHandler : IHandler<FetchUsersCommand, PagedResponseDTO<UserSummaryDTO>>
    {
        #region Attributes
        private const int MaxPageSize = 100;

        private readonly IUnitOfWork uow;
        #endregion

        #region Properties
        #endregion

        public FetchUsersHandler(
            IUnitOfWork uow)
        {
            this.uow = uow;
        }

        #region Methods
        public async Task<PagedResponseDTO<UserSummaryDTO>> Handle(
            FetchUsersCommand command)
        {
            var queries = command.Queries;

            // Enforce safe boundaries defaults
            int pageNumber = queries.PageNumber < 1 ? 1 : queries.PageNumber;
            int pageSize = queries.PageSize < 1 ? 10 : Math.Min(queries.PageSize, MaxPageSize);

            // Retrieve users and paging
            var userRepo = uow.GetRepository<IUserRepository>();
            var (users, totalCount) = await userRepo.GetPagedUsersAsync(
                queries.SearchTerm,
                queries.Role,
                queries.IsActive,
                pageNumber,
                pageSize);

            // Map to result; hashes and tokens never leave the server
            var dtos = users.Select(user => new UserSummaryDTO
            {
                ID = user.ID,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                IsActive = user.IsActive,
                DeactivationReason = user.DeactivationReason,
                HasPassword = user.PasswordHash != null,
                HasGoogle = user.GoogleID != null,
                CreatedAt = user.CreatedAt,
                LastLogin = user.LastLogin,
            }).ToList();

            return new PagedResponseDTO<UserSummaryDTO>(
                dtos,
                totalCount,
                pageNumber,
                pageSize);
        }
        #endregion
    }
}

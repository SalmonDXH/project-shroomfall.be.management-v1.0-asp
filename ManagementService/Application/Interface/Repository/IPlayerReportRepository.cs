using Application.Interface.Repository.Base;
using Domain.ModerationDomain;

namespace Application.Interface.Repository
{
    public interface IPlayerReportRepository : IGenericRepository<PlayerReport>, IRepository
    {
        Task<int> CountPendingByReporterAsync(
            string reporterUserId);
    }
}
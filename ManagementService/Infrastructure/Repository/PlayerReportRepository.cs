using Application.Interface.Repository;
using Domain.ModerationDomain;
using Infrastructure.Persistence;
using Infrastructure.Repository.Base;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository
{
    public class PlayerReportRepository : GenericRepository<PlayerReport>, IPlayerReportRepository
    {
        #region Attributes
        #endregion

        #region Properties
        #endregion

        public PlayerReportRepository(
            ManagementDBContext context) : base(context) { }

        #region Methods
        public async Task<int> CountPendingByReporterAsync(
            string reporterUserId)
        {
            return await dbSet.CountAsync(x => x.ReporterUserID == reporterUserId && x.Status == PlayerReportStatus.Pending);
        }
        #endregion
    }
}
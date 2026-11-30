using Domain.ModerationDomain;

namespace Application.Interface.Utility
{
    public interface IReportNotifier
    {
        /// <summary>
        /// Posts the report with its screenshot to the moderator channel and returns the posted message ID.
        /// </summary>
        Task<ulong> PostReportAsync(
            PlayerReport report,
            string reporterName,
            string targetName,
            byte[] image,
            string imageFileName);
    }
}
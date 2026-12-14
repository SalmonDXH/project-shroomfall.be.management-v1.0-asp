using Domain.ModerationDomain;

namespace Application.Interface.Utility
{
    public interface IReportNotifier
    {
        Task<ulong> PostReportAsync(
            PlayerReport report,
            string reporterName,
            string targetName,
            byte[] image,
            string imageFileName);
    }
}
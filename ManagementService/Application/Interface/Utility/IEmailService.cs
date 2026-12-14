using Domain.IdentityDomain;

namespace Application.Interface.Utility
{
    public interface IEmailService
    {
        Task SendTransactionResultAsync(
            string toEmail,
            string userName,
            UserTransaction transaction,
            CancellationToken cancellationToken = default);
        Task SendReportResultAsync(
            string toEmail,
            string userName,
            bool isActionTaken,
            string? note,
            CancellationToken cancellationToken = default);
        Task SendAccountStatusAsync(
            string toEmail,
            string userName,
            bool isActive,
            string? reason,
            CancellationToken cancellationToken = default);
    }
}
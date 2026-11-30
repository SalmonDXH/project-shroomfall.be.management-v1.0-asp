using Domain.IdentityDomain;

namespace Application.Interface.Utility
{
    public interface IEmailService
    {
        /// <summary>
        /// Tells the buyer how their currency bundle purchase ended (credited, paid but pending, or cancelled).
        /// </summary>
        Task SendTransactionResultAsync(
            string toEmail,
            string userName,
            UserTransaction transaction,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Tells the reporter whether moderators took action on their report.
        /// </summary>
        Task SendReportResultAsync(
            string toEmail,
            string userName,
            bool isActionTaken,
            string? note,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Tells the user their account was banned (isActive = false) or unbanned (isActive = true).
        /// </summary>
        Task SendAccountStatusAsync(
            string toEmail,
            string userName,
            bool isActive,
            string? reason,
            CancellationToken cancellationToken = default);
    }
}
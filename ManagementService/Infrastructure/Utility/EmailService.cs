using Application.Interface.Utility;
using Contract.Enum.IdentityDomain;
using Domain.DomainException;
using Domain.IdentityDomain;
using Google.Apis.Gmail.v1;
using Google.Apis.Gmail.v1.Data;
using ResponseCode;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace Infrastructure.Utility
{
    public class EmailService : IEmailService
    {
        #region Attributes
        private readonly GmailService gmail;
        private readonly string sender;
        #endregion

        #region Properties
        #endregion

        public EmailService(
            GmailService gmail,
            string sender)
        {
            this.gmail = gmail;
            this.sender = sender;
        }

        #region Methods
        public Task SendTransactionResultAsync(
            string toEmail,
            string userName,
            UserTransaction transaction,
            CancellationToken cancellationToken = default)
        {
            var (subject, html) = EmailTemplate.TransactionResult(userName, transaction);
            return SendAsync(toEmail, subject, html, cancellationToken);
        }

        public Task SendReportResultAsync(
            string toEmail,
            string userName,
            bool isActionTaken,
            string? note,
            CancellationToken cancellationToken = default)
        {
            var (subject, html) = EmailTemplate.ReportResult(userName, isActionTaken, note);
            return SendAsync(toEmail, subject, html, cancellationToken);
        }

        public Task SendAccountStatusAsync(
            string toEmail,
            string userName,
            bool isActive,
            string? reason,
            CancellationToken cancellationToken = default)
        {
            var (subject, html) = EmailTemplate.AccountStatus(userName, isActive, reason);
            return SendAsync(toEmail, subject, html, cancellationToken);
        }

        private async Task SendAsync(
            string toEmail,
            string subject,
            string html,
            CancellationToken cancellationToken)
        {
            // Reject anything that is not a single plain address, so it cannot inject extra headers
            if (string.IsNullOrWhiteSpace(toEmail)
                || toEmail.IndexOfAny(new[] { '\r', '\n', ',', ';' }) >= 0
                || !MailAddress.TryCreate(toEmail, out var recipient))
                throw new BadRequest(
                    InfrastructureCode.EmailServiceCode.InvalidRecipient,
                    $"Email '{subject}' not sent. Recipient address '{toEmail}' is invalid.");

            var mime = new StringBuilder()
                .Append($"From: {sender}\r\n")
                .Append($"To: {recipient.Address}\r\n")
                .Append($"Subject: =?UTF-8?B?{Convert.ToBase64String(Encoding.UTF8.GetBytes(subject))}?=\r\n")
                .Append("MIME-Version: 1.0\r\n")
                .Append("Content-Type: text/html; charset=UTF-8\r\n")
                .Append("Content-Transfer-Encoding: base64\r\n\r\n")
                .Append(Convert.ToBase64String(Encoding.UTF8.GetBytes(html), Base64FormattingOptions.InsertLineBreaks))
                .ToString();

            // Gmail API wants the whole message as base64url
            var raw = Convert.ToBase64String(Encoding.UTF8.GetBytes(mime))
                .Replace('+', '-')
                .Replace('/', '_')
                .TrimEnd('=');

            try
            {
                await gmail.Users.Messages
                    .Send(new Message { Raw = raw }, "me")
                    .ExecuteAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InternalException(
                    InfrastructureCode.EmailServiceCode.SendFailed,
                    $"Email '{subject}' to '{recipient.Address}' failed to send: {ex.Message}");
            }
        }
        #endregion
    }

    public static class EmailTemplate
    {
        #region Attributes
        private const string GameName = "Shroomfall";
        #endregion

        #region Properties
        #endregion

        #region Methods
        public static (string Subject, string Html) TransactionResult(
            string userName,
            UserTransaction transaction)
        {
            var (title, summary) = transaction.Status switch
            {
                UserTransactionStatus.Credited => ("Purchase complete", $"Your payment was received and {transaction.Amount:N0} currency has been added to your account."),
                UserTransactionStatus.Paid => ("Payment received", "Your payment was received. The currency will be added to your account shortly."),
                UserTransactionStatus.Cancelled => ("Purchase cancelled", "Your purchase was cancelled and you have not been charged."),
                _ => ("Purchase pending", "Your purchase is waiting for payment.")
            };

            var rows = Row("Order code", transaction.OrderCode.ToString(CultureInfo.InvariantCulture))
                + Row("Currency", transaction.Amount.ToString("N0", CultureInfo.InvariantCulture))
                + Row("Price", $"{transaction.Price.ToString("N0", CultureInfo.InvariantCulture)} VND")
                + Row("Date (UTC)", transaction.CreatedAt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture));

            return ($"{GameName} - {title}", Layout(title, userName, $"<p>{Encode(summary)}</p><table style=\"border-collapse:collapse;width:100%\">{rows}</table>"));
        }

        public static (string Subject, string Html) ReportResult(
            string userName,
            bool isActionTaken,
            string? note)
        {
            var title = "Your report has been reviewed";
            var summary = isActionTaken
                ? "Thank you for your report. Our moderators reviewed it and took action against the reported player."
                : "Thank you for your report. Our moderators reviewed it and did not find a rule violation this time.";

            return ($"{GameName} - {title}", Layout(title, userName, $"<p>{Encode(summary)}</p>{Note("Moderator note", note)}"));
        }

        public static (string Subject, string Html) AccountStatus(
            string userName,
            bool isActive,
            string? reason)
        {
            var title = isActive ? "Your account has been reactivated" : "Your account has been suspended";
            var summary = isActive
                ? "Your account is active again. You can sign in and play as usual."
                : "Your account has been suspended for breaking the game rules. You cannot sign in until it is reactivated.";

            return ($"{GameName} - {title}", Layout(title, userName, $"<p>{Encode(summary)}</p>{Note("Reason", reason)}"));
        }

        private static string Layout(
            string title,
            string userName,
            string content)
        {
            return $"""
                <!DOCTYPE html>
                <html>
                <body style="margin:0;padding:24px;background:#f0f9ff;font-family:Arial,sans-serif;color:#0c4a6e">
                  <div style="max-width:560px;margin:0 auto;background:#ffffff;border-radius:12px;padding:24px">
                    <h2 style="margin-top:0">{Encode(title)}</h2>
                    <p>Hi {Encode(userName)},</p>
                    {content}
                    <p style="margin-top:24px;font-size:12px;color:#64748b">This is an automated message from {GameName}. Please do not reply.</p>
                  </div>
                </body>
                </html>
                """;
        }

        private static string Row(
            string label,
            string value)
        {
            return $"<tr><td style=\"padding:6px 0;color:#64748b\">{Encode(label)}</td><td style=\"padding:6px 0;text-align:right;font-weight:bold\">{Encode(value)}</td></tr>";
        }

        private static string Note(
            string label,
            string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? string.Empty
                : $"<p><strong>{Encode(label)}:</strong> {Encode(value.Trim())}</p>";
        }

        // Every user or moderator supplied value goes through here
        private static string Encode(string value) => WebUtility.HtmlEncode(value);
        #endregion
    }
}
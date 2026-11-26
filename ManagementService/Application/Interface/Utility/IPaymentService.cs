namespace Application.Interface.Utility
{
    public interface IPaymentService
    {
        /// <summary>
        /// Creates a payment link and returns its checkout URL. orderCode must be unique per payment.
        /// </summary>
        Task<PaymentLinkResult> CreatePaymentLinkAsync(
            long orderCode,
            decimal amount,
            string description,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Verifies the signature of a raw webhook body sent by the payment provider.
        /// </summary>
        Task<PaymentWebhookResult> VerifyWebhookAsync(
            string rawBody);
    }

    public record PaymentLinkResult(
        long OrderCode,
        string PaymentLinkId,
        string CheckoutUrl);

    public record PaymentWebhookResult(
        long OrderCode,
        long Amount,
        string PaymentLinkId,
        bool IsSuccess);
}
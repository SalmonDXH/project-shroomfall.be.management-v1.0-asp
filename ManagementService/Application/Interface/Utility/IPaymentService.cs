namespace Application.Interface.Utility
{
    public record PaymentLinkResult(
    long OrderCode,
    string PaymentLinkId,
    string CheckoutUrl);

    public record PaymentWebhookResult(
        long OrderCode,
        long Amount,
        string PaymentLinkId,
        bool IsSuccess);

    public interface IPaymentService
    {
        Task<PaymentLinkResult> CreatePaymentLinkAsync(
            long orderCode,
            decimal amount,
            string description,
            CancellationToken cancellationToken = default);
        Task<PaymentWebhookResult> VerifyWebhookAsync(
            string rawBody);
    }
}
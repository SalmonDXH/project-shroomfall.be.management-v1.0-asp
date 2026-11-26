using Application.Interface.Utility;
using Domain.DomainException;
using PayOS;
using PayOS.Exceptions;
using PayOS.Models.V2.PaymentRequests;
using ResponseCode;

namespace Infrastructure.Utility
{
    public class PaymentService : IPaymentService
    {
        #region Attributes
        // payOS rejects descriptions longer than 25 characters.
        private const int MaxDescriptionLength = 25;
        private const string SuccessCode = "00";

        private readonly PayOSClient client;
        private readonly string returnUrl;
        private readonly string cancelUrl;
        #endregion

        #region Properties
        #endregion

        public PaymentService(
            PayOSClient client,
            string returnUrl,
            string cancelUrl)
        {
            this.client = client;
            this.returnUrl = returnUrl;
            this.cancelUrl = cancelUrl;
        }

        #region Methods
        public async Task<PaymentLinkResult> CreatePaymentLinkAsync(
            long orderCode,
            decimal amount,
            string description,
            CancellationToken cancellationToken = default)
        {
            // payOS charges in VND, which has no fractional unit.
            if (amount <= 0m || amount != decimal.Truncate(amount))
                throw new BadRequest(
                    InfrastructureCode.PaymentServiceCode.AmountNotWholeNumber,
                    $"Payment link creation failed for order '{orderCode}'. Amount must be a positive whole number. Value: {amount}");

            var request = new CreatePaymentLinkRequest
            {
                OrderCode = orderCode,
                Amount = decimal.ToInt64(amount),
                Description = description.Length > MaxDescriptionLength
                    ? description[..MaxDescriptionLength]
                    : description,
                ReturnUrl = returnUrl,
                CancelUrl = cancelUrl
            };

            try
            {
                var response = await client.PaymentRequests.CreateAsync(request);
                return new PaymentLinkResult(response.OrderCode, response.PaymentLinkId, response.CheckoutUrl);
            }
            catch (PayOSException ex)
            {
                throw new InternalException(
                    InfrastructureCode.PaymentServiceCode.CreatePaymentLinkFailed,
                    $"Payment link creation failed for order '{orderCode}': {ex.Message}");
            }
        }

        public async Task<PaymentWebhookResult> VerifyWebhookAsync(
            string rawBody)
        {
            try
            {
                var data = await client.Webhooks.VerifyAsync(rawBody);
                return new PaymentWebhookResult(
                    data.OrderCode,
                    data.Amount,
                    data.PaymentLinkId,
                    data.Code == SuccessCode);
            }
            catch (PayOSException ex)
            {
                throw new Unauthorized(
                    InfrastructureCode.PaymentServiceCode.WebhookVerificationFailed,
                    $"Payment webhook verification failed: {ex.Message}");
            }
        }
        #endregion
    }
}
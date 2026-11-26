using Contract.Enum.IdentityDomain;
using Domain.DomainException;
using ResponseCode;

namespace Domain.IdentityDomain
{
    public class UserTransaction
    {
        #region Attributes
        // payOS requires order codes to be a positive integer <= 9007199254740991.
        private const long MaxOrderCode = 9007199254740991;
        #endregion

        #region Properties
        public long ID { get; private set; }
        public long OrderCode { get; private set; }
        public string? PaymentLinkID { get; private set; }
        public UserTransactionStatus Status { get; private set; }
        public string UserID { get; private set; } = string.Empty;
        public User User { get; private set; } = null!;
        public string CurrencyBundleDefinitionID { get; private set; } = string.Empty;
        public int Amount { get; private set; }
        public decimal Price { get; private set; }
        public DateTime CreatedAt { get; private set; }
        #endregion

        protected UserTransaction() { }

        public UserTransaction(
            string userId,
            string currencyBundleDefinitionId,
            int amount,
            decimal price)
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new BadRequest(
                    DomainCode.UserTransactionCode.InvalidUserId,
                    "Transaction creation failed. User ID cannot be null or empty.");

            if (string.IsNullOrWhiteSpace(currencyBundleDefinitionId))
                throw new BadRequest(
                    DomainCode.UserTransactionCode.InvalidBundleId,
                    $"Transaction creation failed for User ID: '{userId}'. Currency bundle ID cannot be null or empty.");

            OrderCode = GenerateOrderCode();
            Status = UserTransactionStatus.Pending;
            UserID = userId;
            CurrencyBundleDefinitionID = currencyBundleDefinitionId;
            Amount = amount;
            Price = price;
            CreatedAt = DateTime.UtcNow;
        }

        #region Methods
        public void AttachPaymentLink(
            string paymentLinkId)
        {
            EnsureStatus(UserTransactionStatus.Pending, nameof(AttachPaymentLink));

            PaymentLinkID = paymentLinkId;
        }

        public void MarkPaid(
            long paidAmount)
        {
            EnsureStatus(UserTransactionStatus.Pending, nameof(MarkPaid));

            if (paidAmount != Price)
                throw new BadRequest(
                    DomainCode.UserTransactionCode.PaidAmountMismatch,
                    $"Transaction '{OrderCode}' payment rejected. Paid amount {paidAmount} does not match price {Price}.");

            Status = UserTransactionStatus.Paid;
        }

        public void MarkCredited()
        {
            EnsureStatus(UserTransactionStatus.Paid, nameof(MarkCredited));

            Status = UserTransactionStatus.Credited;
        }

        public void Cancel()
        {
            EnsureStatus(UserTransactionStatus.Pending, nameof(Cancel));

            Status = UserTransactionStatus.Cancelled;
        }

        private void EnsureStatus(
            UserTransactionStatus expected,
            string action)
        {
            if (Status != expected)
                throw new BadRequest(
                    DomainCode.UserTransactionCode.InvalidStatusTransition,
                    $"Transaction '{OrderCode}' cannot {action}. Expected status '{expected}' but was '{Status}'.");
        }

        private static long GenerateOrderCode()
        {
            var code = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() * 1000 + Random.Shared.Next(1000);
            return code > MaxOrderCode ? code % MaxOrderCode : code;
        }
        #endregion
    }
}
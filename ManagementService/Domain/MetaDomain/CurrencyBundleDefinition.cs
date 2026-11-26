using Contract.Enum.MetaDomain.Currency;
using Domain.DomainException;
using ResponseCode;

namespace Domain.MetaDomain
{
    public class CurrencyBundleDefinition
    {
        #region Attributes
        #endregion

        #region Properties
        public string ID { get; private set; } = string.Empty;
        public string Name { get; private set; } = string.Empty;
        public int Amount { get; private set; }
        public decimal Price { get; private set; }
        public CurrencyBundleType Type { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime ExpiredAt { get; private set; }
        #endregion

        protected CurrencyBundleDefinition() { }

        public CurrencyBundleDefinition(
            string name,
            int amount,
            decimal price,
            CurrencyBundleType type,
            DateTime expiredAt)
        {
            ID = Guid.NewGuid().ToString();
            CreatedAt = DateTime.UtcNow;
            Validate(ID, name, amount, price, expiredAt, CreatedAt);

            Name = name;
            Amount = amount;
            Price = price;
            Type = type;
            ExpiredAt = expiredAt;
        }

        #region Methods
        public void UpdateFields(
            string name,
            int amount,
            decimal price,
            CurrencyBundleType type,
            DateTime expiredAt)
        {
            Validate(ID, name, amount, price, expiredAt, CreatedAt);

            Name = name;
            Amount = amount;
            Price = price;
            Type = type;
            ExpiredAt = expiredAt;
        }

        public bool IsExpired(DateTime now) => now >= ExpiredAt;

        private static void Validate(
            string id,
            string name,
            int amount,
            decimal price,
            DateTime expiredAt,
            DateTime createdAt)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new BadRequest(
                    DomainCode.CurrencyBundleDefinitionCode.InvalidName,
                    $"Currency bundle validation failed for '{id}'. Name cannot be null or empty.");

            if (amount <= 0)
                throw new BadRequest(
                    DomainCode.CurrencyBundleDefinitionCode.AmountInvalid,
                    $"Currency bundle validation failed for '{id}'. Amount must be greater than 0. Value: {amount}");

            if (price < 0m)
                throw new BadRequest(
                    DomainCode.CurrencyBundleDefinitionCode.PriceNegative,
                    $"Currency bundle validation failed for '{id}'. Price cannot be negative. Value: {price}");

            if (expiredAt <= createdAt)
                throw new BadRequest(
                    DomainCode.CurrencyBundleDefinitionCode.ExpiryInvalid,
                    $"Currency bundle validation failed for '{id}'. Expiry ({expiredAt:O}) must be after creation ({createdAt:O}).");
        }
        #endregion
    }
}
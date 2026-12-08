using Application.Feature.Design.Command;
using Application.Feature.Design.Handler;
using Application.Feature.Payment.Command;
using Application.Feature.Payment.Handler;
using Application.Interface.GrpcClient;
using Application.Interface.Utility;
using Contract.DTO.Feature.Design.Command;
using Contract.Enum.IdentityDomain;
using Contract.Enum.MetaDomain.Currency;
using Domain.DomainException;
using Domain.IdentityDomain;
using Domain.MetaDomain;
using Moq;
using Xunit;

namespace Application.UnitTests
{
    public class UC45_BuyCurrencyBundle
    {
        private readonly Fixture f = new();
        private readonly Mock<IPaymentService> payment = new();
        private BuyCurrencyBundleHandler Sut => new(f.Uow.Object, payment.Object);
        private readonly CurrencyBundleDefinition bundle = new(100, 20000m, CurrencyBundleType.Small, DateTime.UtcNow.AddDays(30));

        public UC45_BuyCurrencyBundle()
        {
            f.Bundles.Setup(r => r.GetByIdAsync(bundle.ID)).ReturnsAsync(bundle);
            payment.Setup(p => p.CreatePaymentLinkAsync(It.IsAny<long>(), It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((long code, decimal _, string _, CancellationToken _) => new PaymentLinkResult(code, "link-1", "https://pay/checkout"));
        }

        [Fact]
        public async Task UTCID01_N_ActiveBundle_ReturnsCheckoutUrl()
        {
            UserTransaction? saved = null;
            f.Transactions.Setup(r => r.AddAsync(It.IsAny<UserTransaction>())).Callback<UserTransaction>(t => saved = t);
            var result = await Sut.Handle(new BuyCurrencyBundleCommand("u1", bundle.ID));
            Assert.Equal("https://pay/checkout", result.CheckoutUrl);
            Assert.Equal(saved!.OrderCode, result.OrderCode);
            Assert.Equal("link-1", saved.PaymentLinkID);
            Assert.Equal(UserTransactionStatus.Pending, saved.Status);
        }

        [Fact]
        public async Task UTCID02_N_ActiveBundle_SavesTransactionBeforeCreatingLink()
        {
            var order = new List<string>();
            f.Uow.Setup(u => u.SaveChangesAsync()).Callback(() => order.Add("save")).ReturnsAsync(1);
            payment.Setup(p => p.CreatePaymentLinkAsync(It.IsAny<long>(), It.IsAny<decimal>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .Callback(() => order.Add("link")).ReturnsAsync(new PaymentLinkResult(1, "link-1", "url"));
            await Sut.Handle(new BuyCurrencyBundleCommand("u1", bundle.ID));
            Assert.Equal(new[] { "save", "link", "save" }, order);
        }

        [Fact]
        public async Task UTCID03_A_BundleNotFound_ThrowsNotFound()
        {
            await Assert.ThrowsAsync<NotFound>(() => Sut.Handle(new BuyCurrencyBundleCommand("u1", "missing")));
        }

        [Fact]
        public async Task UTCID04_B_ExpiredBundle_ThrowsBadRequest()
        {
            var expiring = new CurrencyBundleDefinition(100, 20000m, CurrencyBundleType.Small, DateTime.UtcNow.AddMilliseconds(50));
            f.Bundles.Setup(r => r.GetByIdAsync(expiring.ID)).ReturnsAsync(expiring);
            await Task.Delay(100);
            await Assert.ThrowsAsync<BadRequest>(() => Sut.Handle(new BuyCurrencyBundleCommand("u1", expiring.ID)));
        }

        [Fact]
        public async Task UTCID05_A_EmptyUserId_ThrowsBadRequest()
        {
            await Assert.ThrowsAsync<BadRequest>(() => Sut.Handle(new BuyCurrencyBundleCommand("", bundle.ID)));
        }
    }

    public class UC45_HandlePaymentWebhook
    {
        private readonly Fixture f = new();
        private readonly Mock<IPaymentService> payment = new();
        private readonly Mock<ICurrencyGrpcClient> currency = new();
        private readonly UserTransaction tx = new("u1", "b1", 100, 20000m);
        private HandlePaymentWebhookHandler Sut => new(f.Uow.Object, payment.Object, currency.Object);

        private void Webhook(long amount, bool success = true, long? orderCode = null)
            => payment.Setup(p => p.VerifyWebhookAsync("body")).ReturnsAsync(new PaymentWebhookResult(orderCode ?? tx.OrderCode, amount, "link-1", success));

        public UC45_HandlePaymentWebhook() => f.Transactions.Setup(r => r.GetByOrderCodeAsync(tx.OrderCode)).ReturnsAsync(tx);

        [Fact]
        public async Task UTCID01_N_PaidWebhook_CreditsCurrency()
        {
            Webhook(20000);
            await Sut.Handle(new HandlePaymentWebhookCommand("body"));
            Assert.Equal(UserTransactionStatus.Credited, tx.Status);
            currency.Verify(c => c.CreditCurrencyAsync(tx.ID, "u1", 100, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task UTCID02_N_UnsuccessfulPayment_IsIgnored()
        {
            Webhook(20000, success: false);
            await Sut.Handle(new HandlePaymentWebhookCommand("body"));
            Assert.Equal(UserTransactionStatus.Pending, tx.Status);
        }

        [Fact]
        public async Task UTCID03_N_UnknownOrderCode_ReturnsWithoutError()
        {
            Webhook(20000, orderCode: 123);
            await Sut.Handle(new HandlePaymentWebhookCommand("body"));
            currency.Verify(c => c.CreditCurrencyAsync(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task UTCID04_A_AmountMismatch_ThrowsBadRequest()
        {
            Webhook(1000);
            await Assert.ThrowsAsync<BadRequest>(() => Sut.Handle(new HandlePaymentWebhookCommand("body")));
            Assert.Equal(UserTransactionStatus.Pending, tx.Status);
        }

        [Fact]
        public async Task UTCID05_A_CreditFails_TransactionStaysPaid()
        {
            Webhook(20000);
            currency.Setup(c => c.CreditCurrencyAsync(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>())).ThrowsAsync(new Exception("game down"));
            await Assert.ThrowsAsync<Exception>(() => Sut.Handle(new HandlePaymentWebhookCommand("body")));
            Assert.Equal(UserTransactionStatus.Paid, tx.Status);
        }

        [Fact]
        public async Task UTCID06_N_RetryOnPaidTransaction_CreditsOnce()
        {
            tx.MarkPaid(20000);
            Webhook(20000);
            await Sut.Handle(new HandlePaymentWebhookCommand("body"));
            Assert.Equal(UserTransactionStatus.Credited, tx.Status);
            currency.Verify(c => c.CreditCurrencyAsync(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task UTCID07_N_AlreadyCredited_DoesNothing()
        {
            tx.MarkPaid(20000);
            tx.MarkCredited();
            Webhook(20000);
            await Sut.Handle(new HandlePaymentWebhookCommand("body"));
            currency.Verify(c => c.CreditCurrencyAsync(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task UTCID08_A_InvalidSignature_ThrowsUnauthorized()
        {
            payment.Setup(p => p.VerifyWebhookAsync("forged")).ThrowsAsync(new Unauthorized("sig", "bad signature"));
            await Assert.ThrowsAsync<Unauthorized>(() => Sut.Handle(new HandlePaymentWebhookCommand("forged")));
        }
    }

    public class UC14_1_CreateCurrencyBundle
    {
        private readonly Fixture f = new();
        private CreateCurrencyBundleDefinitionHandler Sut => new(f.Uow.Object);
        private static UpsertCurrencyBundleDefinitionDTO Dto(int amount = 100, decimal price = 20000m, int days = 30)
            => new() { Amount = amount, Price = price, Type = CurrencyBundleType.Medium, ExpiredAt = DateTime.UtcNow.AddDays(days) };

        [Fact]
        public async Task UTCID01_N_ValidBundle_IsSaved()
        {
            await Sut.Handle(new CreateCurrencyBundleDefinitionCommand("designer", Dto()));
            f.Bundles.Verify(r => r.AddAsync(It.Is<CurrencyBundleDefinition>(b => b.Amount == 100 && b.Price == 20000m)), Times.Once);
            f.Uow.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UTCID02_B_FreeBundlePriceZero_IsSaved()
        {
            await Sut.Handle(new CreateCurrencyBundleDefinitionCommand("designer", Dto(price: 0m)));
            f.Bundles.Verify(r => r.AddAsync(It.IsAny<CurrencyBundleDefinition>()), Times.Once);
        }

        [Fact]
        public async Task UTCID03_B_AmountZero_ThrowsBadRequest()
        {
            await Assert.ThrowsAsync<BadRequest>(() => Sut.Handle(new CreateCurrencyBundleDefinitionCommand("designer", Dto(amount: 0))));
        }

        [Fact]
        public async Task UTCID04_A_NegativePrice_ThrowsBadRequest()
        {
            await Assert.ThrowsAsync<BadRequest>(() => Sut.Handle(new CreateCurrencyBundleDefinitionCommand("designer", Dto(price: -1m))));
        }

        [Fact]
        public async Task UTCID05_A_ExpiryInPast_ThrowsBadRequest()
        {
            await Assert.ThrowsAsync<BadRequest>(() => Sut.Handle(new CreateCurrencyBundleDefinitionCommand("designer", Dto(days: -1))));
            f.Bundles.Verify(r => r.AddAsync(It.IsAny<CurrencyBundleDefinition>()), Times.Never);
        }
    }

    public class UC14_1_UpdateCurrencyBundle
    {
        private readonly Fixture f = new();
        private readonly CurrencyBundleDefinition bundle = new(100, 20000m, CurrencyBundleType.Small, DateTime.UtcNow.AddDays(30));
        private UpdateCurrencyBundleDefinitionHandler Sut => new(f.Uow.Object);

        public UC14_1_UpdateCurrencyBundle() => f.Bundles.Setup(r => r.GetByIdAsync(bundle.ID)).ReturnsAsync(bundle);

        [Fact]
        public async Task UTCID01_N_ValidFields_UpdatesBundle()
        {
            await Sut.Handle(new UpdateCurrencyBundleDefinitionCommand("designer", bundle.ID, new UpsertCurrencyBundleDefinitionDTO { Amount = 500, Price = 90000m, Type = CurrencyBundleType.Large, ExpiredAt = DateTime.UtcNow.AddDays(60) }));
            Assert.Equal(500, bundle.Amount);
            Assert.Equal(CurrencyBundleType.Large, bundle.Type);
            f.Uow.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UTCID02_A_BundleNotFound_ThrowsNotFound()
        {
            await Assert.ThrowsAsync<NotFound>(() => Sut.Handle(new UpdateCurrencyBundleDefinitionCommand("designer", "missing", new UpsertCurrencyBundleDefinitionDTO { Amount = 1, ExpiredAt = DateTime.UtcNow.AddDays(1) })));
        }

        [Fact]
        public async Task UTCID03_B_NegativeAmount_KeepsOldValues()
        {
            await Assert.ThrowsAsync<BadRequest>(() => Sut.Handle(new UpdateCurrencyBundleDefinitionCommand("designer", bundle.ID, new UpsertCurrencyBundleDefinitionDTO { Amount = -5, Price = 1m, ExpiredAt = DateTime.UtcNow.AddDays(1) })));
            Assert.Equal(100, bundle.Amount);
            f.Uow.Verify(u => u.SaveChangesAsync(), Times.Never);
        }
    }

    public class UC14_DeleteCurrencyBundle
    {
        private readonly Fixture f = new();
        private DeleteCurrencyBundleDefinitionHandler Sut => new(f.Uow.Object);

        [Fact]
        public async Task UTCID01_N_ExistingBundle_IsDeleted()
        {
            var bundle = new CurrencyBundleDefinition(100, 20000m, CurrencyBundleType.Small, DateTime.UtcNow.AddDays(30));
            f.Bundles.Setup(r => r.GetByIdAsync(bundle.ID)).ReturnsAsync(bundle);
            await Sut.Handle(new DeleteCurrencyBundleDefinitionCommand("designer", bundle.ID));
            f.Bundles.Verify(r => r.DeleteAsync(bundle.ID), Times.Once);
            f.Uow.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UTCID02_A_BundleNotFound_ThrowsNotFound()
        {
            await Assert.ThrowsAsync<NotFound>(() => Sut.Handle(new DeleteCurrencyBundleDefinitionCommand("designer", "missing")));
            f.Bundles.Verify(r => r.DeleteAsync(It.IsAny<string>()), Times.Never);
        }
    }
}

using Application.Feature.Abstraction;
using Application.Feature.Payment.Command;
using Application.Interface.GrpcClient;
using Application.Interface.Repository;
using Application.Interface.Repository.Base;
using Application.Interface.Utility;
using Contract.Enum.IdentityDomain;

namespace Application.Feature.Payment.Handler
{
    public class HandlePaymentWebhookHandler : IHandler<HandlePaymentWebhookCommand>
    {
        #region Attributes
        private readonly IUnitOfWork uow;
        private readonly IPaymentService paymentService;
        private readonly ICurrencyGrpcClient currencyGrpcClient;
        #endregion

        #region Properties
        #endregion

        public HandlePaymentWebhookHandler(
            IUnitOfWork uow,
            IPaymentService paymentService,
            ICurrencyGrpcClient currencyGrpcClient)
        {
            this.uow = uow;
            this.paymentService = paymentService;
            this.currencyGrpcClient = currencyGrpcClient;
        }

        #region Methods
        public async Task Handle(
            HandlePaymentWebhookCommand command)
        {
            // Validate signature (throws Unauthorized when it doesn't match)
            var webhook = await paymentService.VerifyWebhookAsync(command.RawBody);
            if (!webhook.IsSuccess)
                return;

            // Unknown order: payOS sends a test webhook with a fake order code when the URL is registered,
            // and it must get a 2xx back.
            var transactionRepo = uow.GetRepository<IUserTransactionRepository>();
            var transaction = await transactionRepo.GetByOrderCodeAsync(webhook.OrderCode);
            if (transaction == null)
                return;

            // Apply payment (persist before crediting, so a failed credit stays Paid and can be retried)
            if (transaction.Status == UserTransactionStatus.Pending)
            {
                transaction.MarkPaid(webhook.Amount);
                await uow.SaveChangesAsync();
            }

            // Apply credit. On failure this throws, the transaction stays Paid, and the webhook gets an error response.
            if (transaction.Status == UserTransactionStatus.Paid)
            {
                await currencyGrpcClient.CreditCurrencyAsync(
                    transaction.ID,
                    transaction.UserID,
                    transaction.Amount);

                transaction.MarkCredited();
                await uow.SaveChangesAsync();
            }
        }
        #endregion
    }
}
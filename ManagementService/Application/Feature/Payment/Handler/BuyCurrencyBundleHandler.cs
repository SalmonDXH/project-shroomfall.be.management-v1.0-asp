using Application.Feature.Abstraction;
using Application.Feature.Payment.Command;
using Application.Interface.Repository;
using Application.Interface.Repository.Base;
using Application.Interface.Utility;
using Contract.DTO.Feature.Payment.Response;
using Domain.DomainException;
using Domain.IdentityDomain;
using ResponseCode;

namespace Application.Feature.Payment.Handler
{
    public class BuyCurrencyBundleHandler : IHandler<BuyCurrencyBundleCommand, CurrencyBundlePaymentDTO>
    {
        #region Attributes
        private readonly IUnitOfWork uow;
        private readonly IPaymentService paymentService;
        #endregion

        #region Properties
        #endregion

        public BuyCurrencyBundleHandler(
            IUnitOfWork uow,
            IPaymentService paymentService)
        {
            this.uow = uow;
            this.paymentService = paymentService;
        }

        #region Methods
        public async Task<CurrencyBundlePaymentDTO> Handle(
            BuyCurrencyBundleCommand command)
        {
            // Validate bundle is purchasable
            var bundleRepo = uow.GetRepository<ICurrencyBundleDefinitionRepository>();
            var bundle = await bundleRepo.GetByIdAsync(command.CurrencyBundleDefinitionID);
            if (bundle == null)
                throw new NotFound(
                    ApplicationCode.PaymentHandlerCode.CurrencyBundleNotFound,
                    $"Currency bundle '{command.CurrencyBundleDefinitionID}' was not found.");

            if (bundle.IsExpired(DateTime.UtcNow))
                throw new BadRequest(
                    ApplicationCode.PaymentHandlerCode.CurrencyBundleExpired,
                    $"Currency bundle '{bundle.ID}' expired at {bundle.ExpiredAt:O}.");

            // Persist the pending transaction before creating the payment link,
            // so every link payOS can be paid through has a matching row.
            var transactionRepo = uow.GetRepository<IUserTransactionRepository>();
            var transaction = new UserTransaction(
                command.UserID,
                bundle.ID,
                bundle.Amount,
                bundle.Price);

            await transactionRepo.AddAsync(transaction);
            await uow.SaveChangesAsync();

            // Create payment link
            var link = await paymentService.CreatePaymentLinkAsync(
                transaction.OrderCode,
                transaction.Price,
                $"{bundle.ID}");

            transaction.AttachPaymentLink(link.PaymentLinkId);
            await uow.SaveChangesAsync();

            return new CurrencyBundlePaymentDTO
            {
                OrderCode = transaction.OrderCode,
                CheckoutUrl = link.CheckoutUrl
            };
        }
        #endregion
    }
}
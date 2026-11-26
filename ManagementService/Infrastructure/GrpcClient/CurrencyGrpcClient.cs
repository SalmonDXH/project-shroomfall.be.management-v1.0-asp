using Application.Interface.GrpcClient;
using Contract.Grpc.Currency;
using Domain.DomainException;
using Grpc.Core;
using ResponseCode;

namespace Infrastructure.GrpcClient
{
    public class CurrencyGrpcClient : ICurrencyGrpcClient
    {
        #region Attributes
        private readonly CurrencyService.CurrencyServiceClient client;
        #endregion

        #region Properties
        #endregion

        public CurrencyGrpcClient(
            CurrencyService.CurrencyServiceClient client)
        {
            this.client = client;
        }

        #region Methods
        public async Task CreditCurrencyAsync(
            long transactionId,
            string userId,
            int amount,
            CancellationToken cancellationToken = default)
        {
            try
            {
                await client.CreditCurrencyAsync(
                    new CreditCurrencyRequest
                    {
                        TransactionId = transactionId,
                        UserId = userId,
                        Amount = amount
                    },
                    cancellationToken: cancellationToken);
            }
            catch (RpcException ex)
            {
                throw new InternalException(
                    InfrastructureCode.CurrencyGrpcClientCode.CreditFailed,
                    $"Currency credit for transaction '{transactionId}' failed in the game service ({ex.StatusCode}): {ex.Status.Detail}");
            }
        }
        #endregion
    }
}
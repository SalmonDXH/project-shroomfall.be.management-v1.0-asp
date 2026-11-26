namespace Application.Interface.GrpcClient
{
    public interface ICurrencyGrpcClient
    {
        Task CreditCurrencyAsync(
            long transactionId,
            string userId,
            int amount,
            CancellationToken cancellationToken = default);
    }
}
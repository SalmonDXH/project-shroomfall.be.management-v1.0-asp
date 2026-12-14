namespace Application.Interface.GrpcClient
{
    public interface IPlayerGrpcClient
    {
        Task<string?> GetPlayerOwnerAsync(
            string playerInstanceId,
            CancellationToken cancellationToken = default);
        Task KickPlayerAsync(
            string userId,
            string reason,
            CancellationToken cancellationToken = default);
    }
}
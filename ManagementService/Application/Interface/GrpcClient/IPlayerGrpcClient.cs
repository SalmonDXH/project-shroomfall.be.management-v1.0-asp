namespace Application.Interface.GrpcClient
{
    public interface IPlayerGrpcClient
    {
        /// <summary>
        /// Returns the user ID that owns a loaded player instance, or null when the game service has no such player.
        /// </summary>
        Task<string?> GetPlayerOwnerAsync(
            string playerInstanceId,
            CancellationToken cancellationToken = default);
    }
}
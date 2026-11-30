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

        /// <summary>
        /// Tells the game service to announce the ban to the player and unload their session. No-op when the player is offline.
        /// </summary>
        Task KickPlayerAsync(
            string userId,
            string reason,
            CancellationToken cancellationToken = default);
    }
}
using Application.Interface.GrpcClient;
using Contract.Grpc.Player;
using Domain.DomainException;
using Grpc.Core;
using ResponseCode;

namespace Infrastructure.GrpcClient
{
    public class PlayerGrpcClient : IPlayerGrpcClient
    {
        #region Attributes
        private readonly PlayerService.PlayerServiceClient client;
        #endregion

        #region Properties
        #endregion

        public PlayerGrpcClient(
            PlayerService.PlayerServiceClient client)
        {
            this.client = client;
        }

        #region Methods
        public async Task<string?> GetPlayerOwnerAsync(
            string playerInstanceId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await client.GetPlayerOwnerAsync(
                    new GetPlayerOwnerRequest { PlayerInstanceId = playerInstanceId },
                    cancellationToken: cancellationToken);

                return string.IsNullOrEmpty(response.UserId) ? null : response.UserId;
            }
            catch (RpcException ex)
            {
                throw new InternalException(
                    InfrastructureCode.PlayerGrpcClientCode.LookupFailed,
                    $"Owner lookup for player instance '{playerInstanceId}' failed in the game service ({ex.StatusCode}): {ex.Status.Detail}");
            }
        }

        public async Task KickPlayerAsync(
            string userId,
            string reason,
            CancellationToken cancellationToken = default)
        {
            try
            {
                await client.KickPlayerAsync(
                    new KickPlayerRequest { UserId = userId, Reason = reason ?? string.Empty },
                    cancellationToken: cancellationToken);
            }
            catch (RpcException ex)
            {
                throw new InternalException(
                    InfrastructureCode.PlayerGrpcClientCode.KickFailed,
                    $"Kick for user '{userId}' failed in the game service ({ex.StatusCode}): {ex.Status.Detail}");
            }
        }
        #endregion
    }
}
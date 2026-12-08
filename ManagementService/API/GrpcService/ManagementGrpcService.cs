using Application.Feature.Abstraction;
using Application.Feature.Design.Command;
using Contract.Grpc.Management;
using Grpc.Core;

namespace API.GrpcService
{
    public class ManagementGrpcService : DefinitionService.DefinitionServiceBase
    {
        #region Attributes
        private readonly IDispatcher dispatcher;
        #endregion

        #region Properties
        #endregion

        public ManagementGrpcService(
            IDispatcher dispatcher)
        {
            this.dispatcher = dispatcher;
        }

        #region Methods
        public override async Task<DefinitionCacheResponse> RequestDefinitionCache(
            DefinitionCacheRequest request,
            ServerCallContext context)
        {
            await dispatcher.Send<RequestDefinitionCacheCommand>(
                new RequestDefinitionCacheCommand(context.CancellationToken, request.FullResync)
            );

            return new DefinitionCacheResponse
            {
                Accepted = true
            };
        }
        #endregion
    }
}
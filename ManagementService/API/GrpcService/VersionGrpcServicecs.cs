using Application.Feature.Abstraction;
using Application.Feature.Design.Command;
using Contract.Grpc.Version;
using Grpc.Core;

namespace API.GrpcService
{
    public class VersionGrpcService : VersionService.VersionServiceBase
    {
        #region Attributes
        private readonly IDispatcher dispatcher;
        #endregion

        #region Properties
        #endregion

        public VersionGrpcService(
            IDispatcher dispatcher)
        {
            this.dispatcher = dispatcher;
        }

        #region Methods
        public override async Task<VersionCacheResponse> RequestVersionCache(
            VersionCacheRequest request,
            ServerCallContext context)
        {
            var version = await dispatcher.Send<FetchDefinitionVersionCommand, long>(
                new FetchDefinitionVersionCommand()
            );

            return new VersionCacheResponse
            {
                Version = version
            };
        }
        #endregion
    }
}
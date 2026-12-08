using Application.Feature.Abstraction;
using Application.Feature.Design.Command;
using Application.Interface.Messaging.Publisher;
using Application.Interface.Repository;
using Application.Interface.Repository.Base;
using Application.Service.DesignService;
using Contract;
using Contract.DTO.Messaging;

namespace Application.Feature.Design.Handler
{
    public class RequestDefinitionCacheHandler : IHandler<RequestDefinitionCacheCommand>
    {
        #region Attributes
        private readonly IUnitOfWork uow;
        private readonly CacheBuilder cacheBuilder;
        private readonly IGameStartupPublisher gameStartupPublisher;
        private readonly IDefinitionCachePublisher definitionCachePublisher;
        #endregion

        #region Properties
        #endregion

        public RequestDefinitionCacheHandler(
            IUnitOfWork uow,
            CacheBuilder cacheBuilder,
            IGameStartupPublisher gameStartupPublisher,
            IDefinitionCachePublisher definitionCachePublisher)
        {
            this.definitionCachePublisher = definitionCachePublisher;
            this.uow = uow;
            this.cacheBuilder = cacheBuilder;
            this.gameStartupPublisher = gameStartupPublisher;
        }

        #region Methods
        public async Task Handle(
            RequestDefinitionCacheCommand command)
        {
            // Get current version
            var definitionVersionLogRepo = uow.GetRepository<IDefinitionVersionLogRepository>();
            var latest = await definitionVersionLogRepo.GetLatest(Constraint.GLOBAL_DEFINITION_VERSION);
            var version = latest?.Version ?? 0;

            var definitionCache = await cacheBuilder.BuildAsync(version);

            // The game missed a partial release: reload its cache without rebooting the world
            if (command.FullResync)
            {
                await definitionCachePublisher.PublishAsync(definitionCache, command.CancellationToken);
                return;
            }

            // Start the game service with cache data
            await gameStartupPublisher.PublishAsync(new GameStartupDTO() { DefinitionCache = definitionCache }, command.CancellationToken);
        }
        #endregion
    }
}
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
        #endregion

        #region Properties
        #endregion

        public RequestDefinitionCacheHandler(
            IUnitOfWork uow,
            CacheBuilder cacheBuilder,
            IGameStartupPublisher gameStartupPublisher)
        {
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

            // Start the game service with cache data
            var definitionCache = await cacheBuilder.BuildAsync(version);
            await gameStartupPublisher.PublishAsync(new GameStartupDTO() { DefinitionCache = definitionCache }, command.CancellationToken);
        }
        #endregion
    }
}
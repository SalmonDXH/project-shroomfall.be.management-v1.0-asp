using Application.Feature.Abstraction;
using Application.Feature.Design.Command;
using Application.Interface.Messaging.Publisher;
using Application.Interface.Repository;
using Application.Interface.Repository.Base;
using Application.Service.DesignService;
using Contract;
using Domain;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Application.Feature.Design.Handler
{
    public class UpdateDefinitionHandler : IHandler<UpdateDefinitionCommand>
    {
        #region Attributes
        private readonly CacheBuilder cacheBuilder;
        private readonly IUnitOfWork uow;
        private readonly IDefinitionCachePublisher definitionCachePublisher;
        private readonly ILogger<UpdateDefinitionHandler> logger;
        #endregion

        #region Properties
        #endregion

        public UpdateDefinitionHandler(
            CacheBuilder cacheBuilder,
            IUnitOfWork uow,
            IDefinitionCachePublisher definitionCachePublisher,
            ILogger<UpdateDefinitionHandler> logger)
        {
            this.cacheBuilder = cacheBuilder;
            this.uow = uow;
            this.definitionCachePublisher = definitionCachePublisher;
            this.logger = logger;
        }

        #region Methods
        public async Task Handle(
            UpdateDefinitionCommand command)
        {
            var dto = command.DTO;

            // Resolve repository
            var definitionVersionLogRepo = uow.GetRepository<IDefinitionVersionLogRepository>();
            var definitionChangeRepo = uow.GetRepository<IDefinitionChangeRepository>();

            // Generate latest version for this key
            var key = dto.Key ?? Constraint.GLOBAL_DEFINITION_VERSION;
            var latest = await definitionVersionLogRepo.GetLatest(key);
            var baseVersion = latest?.Version ?? 0;
            var nextVersion = baseVersion + 1;

            // Build only what changed since the last release (markers written later go to the next release)
            var stopwatch = Stopwatch.StartNew();
            var changes = await definitionChangeRepo.GetPendingAsync();
            var delta = await cacheBuilder.BuildDeltaAsync(baseVersion, nextVersion, changes);
            var buildMs = stopwatch.ElapsedMilliseconds;

            // Apply domain - Create new version log
            var log = new DefinitionVersionLog(
                Guid.NewGuid().ToString(),
                key,
                nextVersion,
                dto.Description);

            // Apply peristence - Save the version and consume the markers together
            await uow.BeginTransactionAsync();
            await definitionVersionLogRepo.AddAsync(log);
            if (changes.Count > 0)
                await definitionChangeRepo.DeleteUpToAsync(changes[^1].ID);
            await uow.CommitAsync();

            // Publish the partial release; if it is lost, the game sees the version gap and resyncs in full
            await definitionCachePublisher.PublishDeltaAsync(delta);

            logger.LogInformation(
                "Definition release {Version}: {ChangeCount} change markers, built in {BuildMs} ms, published in {TotalMs} ms total.",
                nextVersion, changes.Count, buildMs, stopwatch.ElapsedMilliseconds);
        }
        #endregion
    }
}
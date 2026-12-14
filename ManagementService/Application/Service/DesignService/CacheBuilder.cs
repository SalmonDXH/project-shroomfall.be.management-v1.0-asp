using Application.Interface.Repository;
using Application.Interface.Repository.Base;
using AutoMapper;
using Domain;
using Domain.Abstraction;
using Contract.DTO.Definition.EntityDomain.Component;
using Contract.DTO.Definition.LocalizationDomain;
using Contract.DTO.Definition.MetaDomain;
using Contract.DTO.Definition.WorldDomain;
using Contract.DTO.Messaging;

namespace Application.Service.DesignService
{
    public class CacheBuilder
    {
        #region Attributes
        private readonly IMapper mapper;
        private readonly IUnitOfWork uow;
        #endregion

        #region Properties
        #endregion

        public CacheBuilder(
            IMapper mapper,
            IUnitOfWork uow)
        {
            this.mapper = mapper;
            this.uow = uow;
        }

        #region Methods
        public async Task<DefinitionCacheDTO> BuildAsync(
            long version)
        {
            // Resolve all repositories on demand from the Unit of Work
            var aiRepository = uow.GetRepository<IAIDefinitionRepository>();
            var appearanceRepository = uow.GetRepository<IAppearanceDefinitionRepository>();
            var collisionRepository = uow.GetRepository<ICollisionDefinitionRepository>();
            var characteristicRepository = uow.GetRepository<ICharacteristicDefinitionRepository>();
            var inventoryRepository = uow.GetRepository<IInventoryDefinitionRepository>();
            var lifetimeRepository = uow.GetRepository<ILifetimeDefinitionRepository>();
            var projectileRepository = uow.GetRepository<IProjectileDefinitionRepository>();
            var triggeredEffectRepository = uow.GetRepository<ITriggeredEffectDefinitionRepository>();
            var entityRepository = uow.GetRepository<IEntityDefinitionRepository>();
            var localeRepository = uow.GetRepository<ILocaleRepository>();
            var effectRepository = uow.GetRepository<IEffectDefinitionRepository>();
            var itemRepository = uow.GetRepository<IItemDefinitionRepository>();
            var roomRepository = uow.GetRepository<IRoomDefinitionRepository>();
            var runRepository = uow.GetRepository<IRunDefinitionRepository>();

            // Prepare cache data DTO
            var roomDefinitions = await roomRepository.GetAllAsync();
            var runDefinitions = await runRepository.GetAllAsync();
            var definitionCache = new DefinitionCacheDTO
            {
                Version = version,

                Effects = mapper.Map<List<EffectDefinitionDTO>>(await effectRepository.GetAllAsync()),
                Items = mapper.Map<List<ItemDefinitionDTO>>(await itemRepository.GetAllAsync()),
                AIs = mapper.Map<List<AIDefinitionDTO>>(await aiRepository.GetAllAsync()),
                Appearances = mapper.Map<List<AppearanceDefinitionDTO>>(await appearanceRepository.GetAllAsync()),
                Collisions = mapper.Map<List<CollisionDefinitionDTO>>(await collisionRepository.GetAllAsync()),
                Characteristics = mapper.Map<List<CharacteristicDefinitionDTO>>(await characteristicRepository.GetAllAsync()),
                Inventories = mapper.Map<List<InventoryDefinitionDTO>>(await inventoryRepository.GetAllAsync()),
                Lifetimes = mapper.Map<List<LifetimeDefinitionDTO>>(await lifetimeRepository.GetAllAsync()),
                Projectiles = mapper.Map<List<ProjectileDefinitionDTO>>(await projectileRepository.GetAllAsync()),
                TriggeredEffects = mapper.Map<List<TriggeredEffectDefinitionDTO>>(await triggeredEffectRepository.GetAllAsync()),
                Entities = mapper.Map<List<EntityDefinitionDTO>>(await entityRepository.GetAllAsync()),
                Rooms = mapper.Map<List<RoomDefinitionDTO>>(roomDefinitions),
                EntitySpawnRules = mapper.Map<List<EntitySpawnRuleDTO>>(roomDefinitions.SelectMany(room => room.EntitySpawnRules)),
                Cells = mapper.Map<List<CellDTO>>(roomDefinitions.SelectMany(room => room.Cells)),
                Locales = mapper.Map<List<LocaleDTO>>(await localeRepository.GetAllAsync()),
                Runs = mapper.Map<List<RunDefinitionDTO>>(runDefinitions),
                RunLevels = mapper.Map<List<RunLevelDTO>>(runDefinitions.SelectMany(run => run.Levels))
            };

            return definitionCache;
        }

        public async Task<DefinitionDeltaDTO> BuildDeltaAsync(
            long baseVersion,
            long version,
            IReadOnlyCollection<DefinitionChange> changes)
        {
            var delta = new DefinitionDeltaDTO
            {
                BaseVersion = baseVersion,
                Version = version
            };
            var c = delta.Changes;
            c.Version = version;

            // ENTITIES (entity + its 8 components)
            var entityIds = ChangedIds(changes, DefinitionChange.Entity, out var allEntities);
            delta.FullEntities = allEntities;
            if (allEntities || entityIds.Count > 0)
            {
                c.Entities = mapper.Map<List<EntityDefinitionDTO>>(await LoadRoots(uow.GetRepository<IEntityDefinitionRepository>(), allEntities, entityIds));
                c.AIs = mapper.Map<List<AIDefinitionDTO>>(await LoadComponents(uow.GetRepository<IAIDefinitionRepository>(), allEntities, entityIds));
                c.Appearances = mapper.Map<List<AppearanceDefinitionDTO>>(await LoadComponents(uow.GetRepository<IAppearanceDefinitionRepository>(), allEntities, entityIds));
                c.Collisions = mapper.Map<List<CollisionDefinitionDTO>>(await LoadComponents(uow.GetRepository<ICollisionDefinitionRepository>(), allEntities, entityIds));
                c.Characteristics = mapper.Map<List<CharacteristicDefinitionDTO>>(await LoadComponents(uow.GetRepository<ICharacteristicDefinitionRepository>(), allEntities, entityIds));
                c.Inventories = mapper.Map<List<InventoryDefinitionDTO>>(await LoadComponents(uow.GetRepository<IInventoryDefinitionRepository>(), allEntities, entityIds));
                c.Lifetimes = mapper.Map<List<LifetimeDefinitionDTO>>(await LoadComponents(uow.GetRepository<ILifetimeDefinitionRepository>(), allEntities, entityIds));
                c.Projectiles = mapper.Map<List<ProjectileDefinitionDTO>>(await LoadComponents(uow.GetRepository<IProjectileDefinitionRepository>(), allEntities, entityIds));
                c.TriggeredEffects = mapper.Map<List<TriggeredEffectDefinitionDTO>>(await LoadComponents(uow.GetRepository<ITriggeredEffectDefinitionRepository>(), allEntities, entityIds));
                delta.EntityIDs = entityIds;
            }

            // ITEMS
            var itemIds = ChangedIds(changes, DefinitionChange.Item, out var allItems);
            delta.FullItems = allItems;
            if (allItems || itemIds.Count > 0)
            {
                c.Items = mapper.Map<List<ItemDefinitionDTO>>(await LoadRoots(uow.GetRepository<IItemDefinitionRepository>(), allItems, itemIds));
                delta.ItemIDs = itemIds;
            }

            // EFFECTS
            var effectIds = ChangedIds(changes, DefinitionChange.Effect, out var allEffects);
            delta.FullEffects = allEffects;
            if (allEffects || effectIds.Count > 0)
            {
                c.Effects = mapper.Map<List<EffectDefinitionDTO>>(await LoadRoots(uow.GetRepository<IEffectDefinitionRepository>(), allEffects, effectIds));
                delta.EffectIDs = effectIds;
            }

            // ROOMS (room + its cells and spawn rules)
            var roomIds = ChangedIds(changes, DefinitionChange.Room, out var allRooms);
            delta.FullRooms = allRooms;
            if (allRooms || roomIds.Count > 0)
            {
                var rooms = (await LoadRoots(uow.GetRepository<IRoomDefinitionRepository>(), allRooms, roomIds)).ToList();
                c.Rooms = mapper.Map<List<RoomDefinitionDTO>>(rooms);
                c.Cells = mapper.Map<List<CellDTO>>(rooms.SelectMany(room => room.Cells));
                c.EntitySpawnRules = mapper.Map<List<EntitySpawnRuleDTO>>(rooms.SelectMany(room => room.EntitySpawnRules));
                delta.RoomIDs = roomIds;
            }

            // LOCALES (always whole)
            if (changes.Any(x => x.Category == DefinitionChange.Locale))
            {
                delta.FullLocales = true;
                c.Locales = mapper.Map<List<LocaleDTO>>(await uow.GetRepository<ILocaleRepository>().GetAllAsync());
            }

            // RUNS (always whole)
            if (changes.Any(x => x.Category == DefinitionChange.Run))
            {
                var runs = (await uow.GetRepository<IRunDefinitionRepository>().GetAllAsync()).ToList();
                delta.FullRuns = true;
                c.Runs = mapper.Map<List<RunDefinitionDTO>>(runs);
                c.RunLevels = mapper.Map<List<RunLevelDTO>>(runs.SelectMany(run => run.Levels));
            }

            return delta;
        }

        private static List<string> ChangedIds(
            IReadOnlyCollection<DefinitionChange> changes,
            string category,
            out bool all)
        {
            var ids = changes
                .Where(x => x.Category == category)
                .Select(x => x.RootID)
                .Distinct()
                .ToList();

            all = ids.Contains(DefinitionChange.All);
            return all ? new List<string>() : ids;
        }

        private static Task<IEnumerable<T>> LoadRoots<T>(
            IGenericRepository<T> repository,
            bool all,
            List<string> ids) where T : class
        {
            return all ? repository.GetAllAsync() : repository.GetByIdsAsync(ids);
        }

        private static Task<IEnumerable<T>> LoadComponents<T>(
            IDefinitionRepository<T> repository,
            bool all,
            List<string> entityIds) where T : ComponentDefinition
        {
            return all ? repository.GetAllAsync() : repository.GetByEntityIdsAsync(entityIds);
        }
        #endregion
    }
}
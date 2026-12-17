using Application.Feature.Design.Command;
using Application.Feature.Design.Handler;
using Application.Feature.Payment.Command;
using Application.Feature.Payment.Handler;
using Application.Interface.Messaging.Publisher;
using Application.Interface.Repository;
using Application.Interface.Repository.Base;
using Application.Service.DesignService;
using AutoMapper;
using Contract.DTO.Abstraction;
using Contract.DTO.Definition.LocalizationDomain;
using Contract.DTO.Definition.EntityDomain.Component;
using Contract.DTO.Definition.MetaDomain;
using Contract.DTO.Definition.WorldDomain;
using Contract.DTO.Feature.Design.Command;
using Contract.DTO.Messaging;
using Contract.Enum.EntityDomain;
using Contract.Enum.MetaDomain.Effect;
using Contract.Enum.MetaDomain.Item;
using Contract.Enum.WorldDomain;
using Domain;
using Domain.DomainException;
using Domain.LocalizationDomain;
using Domain.EntityDomain;
using Domain.MetaDomain;
using Domain.WorldDomain;
using Moq;
using Xunit;

namespace Application.UnitTests
{
    // Paged fetch handlers share the same page-boundary rule: page < 1 -> 1, size < 1 -> 10
    public class UC07_FetchRoomDefinition
    {
        private readonly Fixture f = new();
        private readonly Mock<IRoomDefinitionRepository> rooms = new();
        private readonly Mock<IMapper> mapper = new();
        private FetchRoomDefinitionHandler Sut => new(f.Uow.Object, mapper.Object);

        public UC07_FetchRoomDefinition()
        {
            f.Uow.Setup(u => u.GetRepository<IRoomDefinitionRepository>()).Returns(rooms.Object);
            rooms.Setup(r => r.GetPagedDefinitionsAsync(It.IsAny<string?>(), It.IsAny<RoomType?>(), It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync((Enumerable.Empty<RoomDefinition>(), 25));
            mapper.Setup(m => m.Map<List<RoomDefinitionDTO>>(It.IsAny<object>())).Returns(new List<RoomDefinitionDTO> { new(), new() });
        }

        [Fact]
        public async Task UTCID01_N_ValidQuery_ReturnsPagedRooms()
        {
            var res = await Sut.Handle(new FetchRoomDefinitionCommand("d1", new RoomDefinitionQueryDTO { SearchTerm = "hub", Type = RoomType.PublicSpace, PageNumber = 2, PageSize = 5 }));
            Assert.Equal(2, res.Items.Count);
            Assert.Equal(25, res.TotalCount);
            Assert.Equal(5, res.TotalPages);
            rooms.Verify(r => r.GetPagedDefinitionsAsync("hub", RoomType.PublicSpace, 2, 5), Times.Once);
        }

        [Fact]
        public async Task UTCID02_B_PageZeroSizeZero_UsesDefaults()
        {
            var res = await Sut.Handle(new FetchRoomDefinitionCommand("d1", new RoomDefinitionQueryDTO { PageNumber = 0, PageSize = 0 }));
            Assert.Equal(1, res.PageNumber);
            Assert.Equal(10, res.PageSize);
        }

        [Fact]
        public async Task UTCID03_B_NegativePage_UsesFirstPage()
        {
            var res = await Sut.Handle(new FetchRoomDefinitionCommand("d1", new RoomDefinitionQueryDTO { PageNumber = -3, PageSize = 20 }));
            Assert.Equal(1, res.PageNumber);
            Assert.Equal(20, res.PageSize);
        }
    }

    public class UC07_FetchEntityDefinition
    {
        private readonly Fixture f = new();
        private readonly Mock<IEntityDefinitionRepository> entities = new();
        private readonly Mock<IMapper> mapper = new();
        private FetchEntityDefinitionHandler Sut => new(f.Uow.Object, mapper.Object);

        public UC07_FetchEntityDefinition()
        {
            f.Uow.Setup(u => u.GetRepository<IEntityDefinitionRepository>()).Returns(entities.Object);
            entities.Setup(r => r.GetPagedDefinitionsAsync(It.IsAny<string?>(), It.IsAny<EntityType?>(), It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync((Enumerable.Empty<EntityDefinition>(), 3));
            mapper.Setup(m => m.Map<List<EntityDefinitionDTO>>(It.IsAny<object>())).Returns(new List<EntityDefinitionDTO> { new(), new(), new() });
        }

        [Fact]
        public async Task UTCID01_N_FilterByType_ReturnsMatchingEntities()
        {
            var res = await Sut.Handle(new FetchEntityDefinitionCommand("d1", new EntityDefinitionQueryDTO { EntityType = EntityType.Creature }));
            Assert.Equal(3, res.Items.Count);
            entities.Verify(r => r.GetPagedDefinitionsAsync(null, EntityType.Creature, 1, 10), Times.Once);
        }

        [Fact]
        public async Task UTCID02_N_NoMatch_ReturnsEmptyPage()
        {
            entities.Setup(r => r.GetPagedDefinitionsAsync(It.IsAny<string?>(), It.IsAny<EntityType?>(), It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync((Enumerable.Empty<EntityDefinition>(), 0));
            mapper.Setup(m => m.Map<List<EntityDefinitionDTO>>(It.IsAny<object>())).Returns(new List<EntityDefinitionDTO>());
            var res = await Sut.Handle(new FetchEntityDefinitionCommand("d1", new EntityDefinitionQueryDTO { SearchTerm = "zzz" }));
            Assert.Empty(res.Items);
            Assert.Equal(0, res.TotalCount);
        }

        [Fact]
        public async Task UTCID03_B_PageSizeZero_UsesDefaultSize()
        {
            var res = await Sut.Handle(new FetchEntityDefinitionCommand("d1", new EntityDefinitionQueryDTO { PageSize = 0 }));
            Assert.Equal(10, res.PageSize);
        }
    }

    public class UC07_FetchItemDefinition
    {
        private readonly Fixture f = new();
        private readonly Mock<IItemDefinitionRepository> items = new();
        private readonly Mock<IMapper> mapper = new();
        private FetchItemDefinitionHandler Sut => new(f.Uow.Object, mapper.Object);

        public UC07_FetchItemDefinition()
        {
            f.Uow.Setup(u => u.GetRepository<IItemDefinitionRepository>()).Returns(items.Object);
            items.Setup(r => r.GetPagedDefinitionsAsync(It.IsAny<string?>(), It.IsAny<ItemType?>(), It.IsAny<ItemCategory?>(), It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync((Enumerable.Empty<ItemDefinition>(), 12));
            mapper.Setup(m => m.Map<List<ItemDefinitionDTO>>(It.IsAny<object>())).Returns(new List<ItemDefinitionDTO> { new() });
        }

        [Fact]
        public async Task UTCID01_N_FilterByTypeAndCategory_PassesFiltersToRepository()
        {
            var res = await Sut.Handle(new FetchItemDefinitionCommand("d1", new ItemDefinitionQueryDTO { SearchTerm = "sword", Type = ItemType.MeleeWeapon, Category = ItemCategory.Melee }));
            Assert.Single(res.Items);
            Assert.Equal(12, res.TotalCount);
            items.Verify(r => r.GetPagedDefinitionsAsync("sword", ItemType.MeleeWeapon, ItemCategory.Melee, 1, 10), Times.Once);
        }

        [Fact]
        public async Task UTCID02_B_PageZero_UsesFirstPage()
        {
            var res = await Sut.Handle(new FetchItemDefinitionCommand("d1", new ItemDefinitionQueryDTO { PageNumber = 0 }));
            Assert.Equal(1, res.PageNumber);
        }

        [Fact]
        public async Task UTCID03_B_TwelveItemsPageSizeFive_HasThreePages()
        {
            var res = await Sut.Handle(new FetchItemDefinitionCommand("d1", new ItemDefinitionQueryDTO { PageSize = 5 }));
            Assert.Equal(3, res.TotalPages);
        }
    }

    public class UC07_FetchEffectDefinition
    {
        private readonly Fixture f = new();
        private readonly Mock<IEffectDefinitionRepository> effects = new();
        private readonly Mock<IMapper> mapper = new();
        private FetchEffectDefinitionHandler Sut => new(f.Uow.Object, mapper.Object);

        public UC07_FetchEffectDefinition()
        {
            f.Uow.Setup(u => u.GetRepository<IEffectDefinitionRepository>()).Returns(effects.Object);
            effects.Setup(r => r.GetPagedDefinitionsAsync(It.IsAny<string?>(), It.IsAny<EffectType?>(), It.IsAny<AttributeType?>(), It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync((Enumerable.Empty<EffectDefinition>(), 4));
            mapper.Setup(m => m.Map<List<EffectDefinitionDTO>>(It.IsAny<object>())).Returns(new List<EffectDefinitionDTO> { new(), new() });
        }

        [Fact]
        public async Task UTCID01_N_FilterByAttribute_PassesFiltersToRepository()
        {
            var res = await Sut.Handle(new FetchEffectDefinitionCommand("d1", new EffectDefinitionQueryDTO { Type = EffectType.Flat, AttributeType = AttributeType.MoveSpeed }));
            Assert.Equal(2, res.Items.Count);
            effects.Verify(r => r.GetPagedDefinitionsAsync(null, EffectType.Flat, AttributeType.MoveSpeed, 1, 10), Times.Once);
        }

        [Fact]
        public async Task UTCID02_B_NegativePageSize_UsesDefaultSize()
        {
            var res = await Sut.Handle(new FetchEffectDefinitionCommand("d1", new EffectDefinitionQueryDTO { PageSize = -1 }));
            Assert.Equal(10, res.PageSize);
        }
    }

    public class UC07_FetchLocalizationEntry
    {
        private readonly Fixture f = new();
        private readonly Mock<ILocaleRepository> locales = new();
        private readonly Mock<IMapper> mapper = new();
        private FetchLocalizationEntryHandler Sut => new(f.Uow.Object, mapper.Object);

        public UC07_FetchLocalizationEntry()
        {
            f.Uow.Setup(u => u.GetRepository<ILocaleRepository>()).Returns(locales.Object);
            locales.Setup(r => r.GetPagedDefinitionsAsync(It.IsAny<string?>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync((Enumerable.Empty<LocalizationEntry>(), 150));
            mapper.Setup(m => m.Map<List<LocalizationEntryDTO>>(It.IsAny<object>())).Returns(new List<LocalizationEntryDTO> { new() });
        }

        [Fact]
        public async Task UTCID01_N_DefaultQuery_UsesPageSizeHundred()
        {
            var res = await Sut.Handle(new FetchLocalizationEntryCommand("d1", new LocalizationEntryQueryDTO { LocaleCode = "vi" }));
            Assert.Equal(100, res.PageSize);
            Assert.Equal(2, res.TotalPages);
            locales.Verify(r => r.GetPagedDefinitionsAsync(null, "vi", 1, 100), Times.Once);
        }

        [Fact]
        public async Task UTCID02_N_SearchTerm_PassedToRepository()
        {
            await Sut.Handle(new FetchLocalizationEntryCommand("d1", new LocalizationEntryQueryDTO { LocaleCode = "en", SearchTerm = "item." }));
            locales.Verify(r => r.GetPagedDefinitionsAsync("item.", "en", 1, 100), Times.Once);
        }

        [Fact]
        public async Task UTCID03_B_PageZero_UsesFirstPage()
        {
            var res = await Sut.Handle(new FetchLocalizationEntryCommand("d1", new LocalizationEntryQueryDTO { LocaleCode = "en", PageNumber = 0 }));
            Assert.Equal(1, res.PageNumber);
        }
    }

    public class UC12_UpdateLocalizationEntry
    {
        private readonly Fixture f = new();
        private readonly Mock<ILocaleRepository> locales = new();
        private UpdateLocalizationEntryHandler Sut => new(f.Uow.Object);

        public UC12_UpdateLocalizationEntry()
        {
            f.Uow.Setup(u => u.GetRepository<ILocaleRepository>()).Returns(locales.Object);
        }

        [Fact]
        public async Task UTCID01_N_ExistingKey_UpdatesValueAndSaves()
        {
            var entry = new LocalizationEntry(Guid.NewGuid(), "item.sword.name", "en", "Old");
            locales.Setup(r => r.GetByKeyAsync("en", "item.sword.name")).ReturnsAsync(entry);
            await Sut.Handle(new UpdateLocalizationEntryCommand("d1", new LocalizationEntryDTO { LocaleCode = "en", Key = "item.sword.name", Value = "Iron Sword", Description = "Weapon name" }));
            Assert.Equal("Iron Sword", entry.Value);
            Assert.Equal("Weapon name", entry.Description);
            f.Uow.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UTCID02_A_UnknownKey_ThrowsBadRequest()
        {
            await Assert.ThrowsAsync<BadRequest>(() => Sut.Handle(new UpdateLocalizationEntryCommand("d1", new LocalizationEntryDTO { LocaleCode = "en", Key = "missing.key", Value = "x" })));
            f.Uow.Verify(u => u.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task UTCID03_A_KeyInOtherLocaleOnly_ThrowsBadRequest()
        {
            locales.Setup(r => r.GetByKeyAsync("en", "item.sword.name")).ReturnsAsync(new LocalizationEntry(Guid.NewGuid(), "item.sword.name", "en", "Sword"));
            await Assert.ThrowsAsync<BadRequest>(() => Sut.Handle(new UpdateLocalizationEntryCommand("d1", new LocalizationEntryDTO { LocaleCode = "vi", Key = "item.sword.name", Value = "Kiem" })));
        }

        [Fact]
        public async Task UTCID04_B_EmptyValue_IsStoredAsEmptyString()
        {
            var entry = new LocalizationEntry(Guid.NewGuid(), "item.sword.name", "en", "Old");
            locales.Setup(r => r.GetByKeyAsync("en", "item.sword.name")).ReturnsAsync(entry);
            await Sut.Handle(new UpdateLocalizationEntryCommand("d1", new LocalizationEntryDTO { LocaleCode = "en", Key = "item.sword.name", Value = "" }));
            Assert.Equal(string.Empty, entry.Value);
        }
    }

    // Item upsert: one service backs FR-16.2 (item metadata), FR-19.2 (crafting recipe) and FR-20.2 (NPC trading)
    public abstract class ItemUpsertBase
    {
        protected readonly Fixture f = new();
        protected readonly Mock<IItemDefinitionRepository> items = new();
        protected readonly Mock<ILocaleRepository> locales = new();
        protected UpsertItemDefinitionHandler Sut => new(f.Uow.Object, new ItemDefinitionService(f.Uow.Object, new LocalizationEntryFactory(f.Uow.Object)));

        protected ItemUpsertBase()
        {
            f.Uow.Setup(u => u.GetRepository<IItemDefinitionRepository>()).Returns(items.Object);
            f.Uow.Setup(u => u.GetRepository<ILocaleRepository>()).Returns(locales.Object);
            locales.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Locale> { new("en", "English", true), new("vi", "Vietnamese") });
        }

        protected static ItemDefinitionDTO Material(string id = "mushroom-cap") => new() { Id = id, Type = ItemType.Material, Category = ItemCategory.Material, MaxStack = 99 };

        protected static ItemDefinitionDTO Consumable(string id = "red-stew") => new()
        {
            Id = id,
            Type = ItemType.Consumable,
            Category = ItemCategory.Consumable,
            MaxStack = 10,
            ConsumableConfig = new ConsumableConfigDTO { EffectDefinitionIDs = new List<string> { "heal-small" } },
            CostConfig = new CostConfigDTO { Method = ItemConsumptionMethod.ConsumeStack }
        };

        protected static ItemDefinition Existing(string id, TradingConfig? trading) => new(
            id, ItemType.Material, ItemCategory.Material, 99, null, 5f, null, null,
            new ItemPresentationDefinition(new LocalizedText { NameKey = $"item.{id}.name", DescriptionKey = $"item.{id}.description" }, id),
            null, null, null, null, null, trading, null, new CostConfig());

        protected Task Upsert(ItemDefinitionDTO dto) => Sut.Handle(new UpsertItemDefinitionCommand("d1", dto));
    }

    public class UC10_UpsertItemDefinition : ItemUpsertBase
    {
        [Fact]
        public async Task UTCID01_N_NewConsumable_AddsItemAndLocalizationKeys()
        {
            await Upsert(Consumable());
            items.Verify(r => r.AddAsync(It.Is<ItemDefinition>(i => i.ID == "red-stew" && i.ConsumableConfig != null)), Times.Once);
            // name + description key for each of the 2 locales
            locales.Verify(r => r.SaveLocalizationEntriesAsync(It.Is<IEnumerable<LocalizationEntry>>(e => e.Count() == 4)), Times.Once);
            f.Uow.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UTCID02_N_ExistingItem_UpdatesWithoutNewLocalization()
        {
            var existing = Existing("mushroom-cap", null);
            items.Setup(r => r.GetByIdAsync("mushroom-cap")).ReturnsAsync(existing);
            var dto = Material(); dto.MaxStack = 50;
            await Upsert(dto);
            Assert.Equal(50, existing.MaxStack);
            items.Verify(r => r.UpdateAsync(existing), Times.Once);
            locales.Verify(r => r.SaveLocalizationEntriesAsync(It.IsAny<IEnumerable<LocalizationEntry>>()), Times.Never);
        }

        [Fact]
        public async Task UTCID09_N_ExistingItem_UpdatesCooldown()
        {
            var existing = Existing("mushroom-cap", null);
            items.Setup(r => r.GetByIdAsync("mushroom-cap")).ReturnsAsync(existing);
            var dto = Material(); dto.Cooldown = 0.6f;
            await Upsert(dto);
            Assert.Equal(0.6f, existing.Cooldown);
        }

        [Fact]
        public async Task UTCID11_N_ExistingItem_ClearsCooldownAndSetsEnergy()
        {
            var existing = Existing("mushroom-cap", null);
            items.Setup(r => r.GetByIdAsync("mushroom-cap")).ReturnsAsync(existing);
            var dto = Material(); dto.Cooldown = null; dto.EnergyConsume = 8f;
            await Upsert(dto);
            Assert.Null(existing.Cooldown);
            Assert.Equal(8f, existing.EnergyConsume);
        }

        [Fact]
        public async Task UTCID12_A_NegativeEnergyConsume_ThrowsBadRequest()
        {
            var dto = Material(); dto.EnergyConsume = -1f;
            await Assert.ThrowsAsync<BadRequest>(() => Upsert(dto));
            items.Verify(r => r.AddAsync(It.IsAny<ItemDefinition>()), Times.Never);
        }

        [Fact]
        public async Task UTCID10_A_NegativeCooldown_ThrowsBadRequest()
        {
            var dto = Material(); dto.Cooldown = -1f;
            await Assert.ThrowsAsync<BadRequest>(() => Upsert(dto));
            items.Verify(r => r.AddAsync(It.IsAny<ItemDefinition>()), Times.Never);
        }

        [Fact]
        public async Task UTCID03_A_ConsumableWithoutConfig_ThrowsBadRequest()
        {
            var dto = Consumable(); dto.ConsumableConfig = null;
            await Assert.ThrowsAsync<BadRequest>(() => Upsert(dto));
            items.Verify(r => r.AddAsync(It.IsAny<ItemDefinition>()), Times.Never);
        }

        [Fact]
        public async Task UTCID04_A_MaterialWithMeleeConfig_ThrowsBadRequest()
        {
            var dto = Material(); dto.MeleeConfig = new MeleeConfigDTO { EntityDefinitionID = "slash" };
            await Assert.ThrowsAsync<BadRequest>(() => Upsert(dto));
        }

        [Fact]
        public async Task UTCID05_A_EquippableWithoutConfig_ThrowsBadRequest()
        {
            var dto = new ItemDefinitionDTO { Id = "cap", Type = ItemType.Equippable, Category = ItemCategory.Equippable };
            await Assert.ThrowsAsync<BadRequest>(() => Upsert(dto));
        }
    }

    public class UC10_ConfigureCraftingRecipe : ItemUpsertBase
    {
        private static ItemDefinitionDTO WithRecipe(params (string id, int qty)[] mats)
        {
            var dto = Consumable();
            dto.RequiredMaterials = mats.Select(m => new RequiredMaterialDTO { MaterialItemDefinitionID = m.id, Quantity = m.qty }).ToList();
            return dto;
        }

        [Fact]
        public async Task UTCID01_N_ValidRecipe_SavesRequiredMaterials()
        {
            await Upsert(WithRecipe(("mushroom-cap", 2), ("water", 1)));
            items.Verify(r => r.UpsertRequiredMaterialsAsync("red-stew", It.Is<IEnumerable<RequiredMaterial>>(m => m.Count() == 2 && m.First().Quantity == 2)), Times.Once);
        }

        [Fact]
        public async Task UTCID02_N_EmptyRecipe_ClearsMaterials()
        {
            await Upsert(WithRecipe());
            items.Verify(r => r.UpsertRequiredMaterialsAsync("red-stew", It.Is<IEnumerable<RequiredMaterial>>(m => !m.Any())), Times.Once);
        }

        [Fact]
        public async Task UTCID03_B_QuantityOne_IsAccepted()
        {
            await Upsert(WithRecipe(("mushroom-cap", 1)));
            items.Verify(r => r.UpsertRequiredMaterialsAsync("red-stew", It.IsAny<IEnumerable<RequiredMaterial>>()), Times.Once);
        }

        [Fact]
        public async Task UTCID04_B_QuantityZero_ThrowsBadRequest()
        {
            await Assert.ThrowsAsync<BadRequest>(() => Upsert(WithRecipe(("mushroom-cap", 0))));
        }

        [Fact]
        public async Task UTCID05_A_BlankMaterialID_ThrowsBadRequest()
        {
            await Assert.ThrowsAsync<BadRequest>(() => Upsert(WithRecipe((" ", 1))));
        }

        [Fact]
        public async Task UTCID06_A_DuplicateMaterial_ThrowsBadRequest()
        {
            await Assert.ThrowsAsync<BadRequest>(() => Upsert(WithRecipe(("mushroom-cap", 1), ("mushroom-cap", 2))));
        }

        [Fact]
        public async Task UTCID07_A_ItemRequiresItself_ThrowsBadRequest()
        {
            await Assert.ThrowsAsync<BadRequest>(() => Upsert(WithRecipe(("RED-STEW", 1))));
            items.Verify(r => r.UpsertRequiredMaterialsAsync(It.IsAny<string>(), It.IsAny<IEnumerable<RequiredMaterial>>()), Times.Never);
        }
    }

    public class UC10_ConfigureNpcTrading : ItemUpsertBase
    {
        [Fact]
        public async Task UTCID01_N_NewItemWithTrading_StoresSellerAndPrice()
        {
            var dto = Material(); dto.TradingConfig = new TradingConfigDTO { Price = 120 };
            await Upsert(dto);
            items.Verify(r => r.AddAsync(It.Is<ItemDefinition>(i => i.TradingConfig != null && i.TradingConfig.Price == 120)), Times.Once);
        }

        [Fact]
        public async Task UTCID02_N_NewItemWithoutTrading_IsNotTradable()
        {
            await Upsert(Material());
            items.Verify(r => r.AddAsync(It.Is<ItemDefinition>(i => i.TradingConfig == null)), Times.Once);
        }

        [Fact]
        public async Task UTCID03_N_ExistingItemNewPrice_UpdatesPrice()
        {
            var existing = Existing("mushroom-cap", new TradingConfig { Price = 100 });
            items.Setup(r => r.GetByIdAsync("mushroom-cap")).ReturnsAsync(existing);
            var dto = Material(); dto.TradingConfig = new TradingConfigDTO { Price = 150 };
            await Upsert(dto);
            Assert.Equal(150, existing.TradingConfig!.Price);
        }

        [Fact]
        public async Task UTCID04_N_ExistingItemTradingRemoved_BecomesNotTradable()
        {
            var existing = Existing("mushroom-cap", new TradingConfig { Price = 100 });
            items.Setup(r => r.GetByIdAsync("mushroom-cap")).ReturnsAsync(existing);
            await Upsert(Material());
            Assert.Null(existing.TradingConfig);
        }
    }

    public class UC11_UpsertEffectDefinition
    {
        private readonly Fixture f = new();
        private readonly Mock<IEffectDefinitionRepository> effects = new();
        private readonly Mock<ILocaleRepository> locales = new();
        private UpsertEffectDefinitionHandler Sut => new(f.Uow.Object, new EffectDefinitionService(f.Uow.Object, new LocalizationEntryFactory(f.Uow.Object)));

        public UC11_UpsertEffectDefinition()
        {
            f.Uow.Setup(u => u.GetRepository<IEffectDefinitionRepository>()).Returns(effects.Object);
            f.Uow.Setup(u => u.GetRepository<ILocaleRepository>()).Returns(locales.Object);
            locales.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Locale> { new("en", "English", true) });
        }

        private static EffectDefinitionDTO Speed(float? duration = 10f, float? interval = null, AttributeType attr = AttributeType.MoveSpeed)
            => new() { Id = "speed-up", Type = EffectType.Percentage, AttributeType = attr, Value = 0.2f, Duration = duration, Interval = interval };

        private Task Upsert(EffectDefinitionDTO dto) => Sut.Handle(new UpsertEffectDefinitionCommand("d1", dto));

        [Fact]
        public async Task UTCID01_N_NewEffect_AddsEffectAndLocalizationKeys()
        {
            await Upsert(Speed());
            effects.Verify(r => r.AddAsync(It.Is<EffectDefinition>(e => e.ID == "speed-up")), Times.Once);
            locales.Verify(r => r.SaveLocalizationEntriesAsync(It.Is<IEnumerable<LocalizationEntry>>(e => e.Count() == 2)), Times.Once);
            f.Uow.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UTCID02_N_ExistingEffect_UpdatesFields()
        {
            var existing = new EffectDefinition("speed-up", EffectType.Flat, AttributeType.MoveSpeed, 1f, 5f, null,
                new EffectPresentationDefinition(new LocalizedText { NameKey = "effect.speed-up.name", DescriptionKey = "effect.speed-up.description" }, "speed-up"));
            effects.Setup(r => r.GetByIdAsync("speed-up")).ReturnsAsync(existing);
            await Upsert(Speed(duration: 30f));
            Assert.Equal(30f, existing.Duration);
            effects.Verify(r => r.UpdateAsync(existing), Times.Once);
        }

        [Fact]
        public async Task UTCID03_A_TargetsHealthDirectly_ThrowsBadRequest()
        {
            await Assert.ThrowsAsync<BadRequest>(() => Upsert(Speed(attr: AttributeType.Health)));
            f.Uow.Verify(u => u.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task UTCID04_B_NegativeDuration_ThrowsBadRequest()
        {
            await Assert.ThrowsAsync<BadRequest>(() => Upsert(Speed(duration: -1f)));
        }

        [Fact]
        public async Task UTCID05_B_ZeroInterval_ThrowsBadRequest()
        {
            await Assert.ThrowsAsync<BadRequest>(() => Upsert(Speed(interval: 0f)));
        }

        [Fact]
        public async Task UTCID06_B_InstantEffectWithInterval_ThrowsBadRequest()
        {
            await Assert.ThrowsAsync<BadRequest>(() => Upsert(Speed(duration: 0f, interval: 1f, attr: AttributeType.HealthRestore)));
        }
    }

    public class UC45_FetchActiveCurrencyBundle
    {
        private readonly Fixture f = new();
        private readonly Mock<IMapper> mapper = new();
        private FetchActiveCurrencyBundleHandler Sut => new(f.Uow.Object, mapper.Object);

        [Fact]
        public async Task UTCID01_N_ActiveBundles_ReturnsMappedList()
        {
            var active = new List<CurrencyBundleDefinition>();
            f.Bundles.Setup(b => b.GetActiveAsync(It.IsAny<DateTime>())).ReturnsAsync(active);
            mapper.Setup(m => m.Map<List<CurrencyBundleDefinitionDTO>>(active)).Returns(new List<CurrencyBundleDefinitionDTO> { new(), new() });
            Assert.Equal(2, (await Sut.Handle(new FetchActiveCurrencyBundleCommand("u1"))).Count);
        }

        [Fact]
        public async Task UTCID02_N_AnyRequest_UsesCurrentUtcTimeAsCutoff()
        {
            f.Bundles.Setup(b => b.GetActiveAsync(It.IsAny<DateTime>())).ReturnsAsync(new List<CurrencyBundleDefinition>());
            var before = DateTime.UtcNow;
            await Sut.Handle(new FetchActiveCurrencyBundleCommand("u1"));
            f.Bundles.Verify(b => b.GetActiveAsync(It.Is<DateTime>(d => d >= before && d <= DateTime.UtcNow && d.Kind == DateTimeKind.Utc)), Times.Once);
        }

        [Fact]
        public async Task UTCID03_B_NoActiveBundle_ReturnsEmptyList()
        {
            f.Bundles.Setup(b => b.GetActiveAsync(It.IsAny<DateTime>())).ReturnsAsync(new List<CurrencyBundleDefinition>());
            mapper.Setup(m => m.Map<List<CurrencyBundleDefinitionDTO>>(It.IsAny<object>())).Returns(new List<CurrencyBundleDefinitionDTO>());
            Assert.Empty(await Sut.Handle(new FetchActiveCurrencyBundleCommand("u1")));
        }
    }

    public class UC07_FetchCurrencyBundleDefinition
    {
        private readonly Fixture f = new();
        private readonly Mock<IMapper> mapper = new();
        private FetchCurrencyBundleDefinitionHandler Sut => new(f.Uow.Object, mapper.Object);

        [Fact]
        public async Task UTCID01_N_AllBundles_SortedByPriceAscending()
        {
            var cheap = new CurrencyBundleDefinition(100, 10000m, Contract.Enum.MetaDomain.Currency.CurrencyBundleType.Small, DateTime.UtcNow.AddDays(30));
            var pricey = new CurrencyBundleDefinition(1000, 90000m, Contract.Enum.MetaDomain.Currency.CurrencyBundleType.Small, DateTime.UtcNow.AddDays(30));
            f.Bundles.Setup(b => b.GetAllAsync()).ReturnsAsync(new[] { pricey, cheap });
            IEnumerable<CurrencyBundleDefinition>? seen = null;
            mapper.Setup(m => m.Map<List<CurrencyBundleDefinitionDTO>>(It.IsAny<object>()))
                .Callback<object>(o => seen = (IEnumerable<CurrencyBundleDefinition>)o)
                .Returns(new List<CurrencyBundleDefinitionDTO>());
            await Sut.Handle(new FetchCurrencyBundleDefinitionCommand("d1"));
            Assert.Equal(new[] { 10000m, 90000m }, seen!.Select(b => b.Price));
        }

        [Fact]
        public async Task UTCID02_B_NoBundles_ReturnsEmptyList()
        {
            f.Bundles.Setup(b => b.GetAllAsync()).ReturnsAsync(Array.Empty<CurrencyBundleDefinition>());
            mapper.Setup(m => m.Map<List<CurrencyBundleDefinitionDTO>>(It.IsAny<object>())).Returns(new List<CurrencyBundleDefinitionDTO>());
            Assert.Empty(await Sut.Handle(new FetchCurrencyBundleDefinitionCommand("d1")));
        }
    }

    public class UC15_PublishContent
    {
        private readonly Fixture f = new();
        private readonly Mock<IDefinitionVersionLogRepository> versions = new();
        private readonly Mock<IDefinitionCachePublisher> publisher = new();
        private readonly Mock<IDefinitionChangeRepository> changes = new();
        private readonly Mock<IMapper> mapper = new();
        private UpdateDefinitionHandler Sut => new(new CacheBuilder(mapper.Object, f.Uow.Object), f.Uow.Object, publisher.Object, Microsoft.Extensions.Logging.Abstractions.NullLogger<UpdateDefinitionHandler>.Instance);

        public UC15_PublishContent()
        {
            // CacheBuilder reads every definition repository: hand out empty mocks for the ones not set up
            f.Uow.DefaultValue = DefaultValue.Mock;
            f.Uow.Setup(u => u.GetRepository<IDefinitionVersionLogRepository>()).Returns(versions.Object);
            f.Uow.Setup(u => u.GetRepository<IDefinitionChangeRepository>()).Returns(changes.Object);
            changes.Setup(c => c.GetPendingAsync()).ReturnsAsync(new List<DefinitionChange>());
        }

        [Fact]
        public async Task UTCID01_N_FirstPublish_CreatesVersionOne()
        {
            await Sut.Handle(new UpdateDefinitionCommand("d1", new UpdateDefinitionDTO { Description = "Initial content" }));
            versions.Verify(v => v.AddAsync(It.Is<DefinitionVersionLog>(l => l.Version == 1 && l.Description == "Initial content")), Times.Once);
            publisher.Verify(p => p.PublishDeltaAsync(It.Is<DefinitionDeltaDTO>(d => d.BaseVersion == 0 && d.Version == 1), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task UTCID02_N_LatestVersionSeven_PublishesVersionEight()
        {
            versions.Setup(v => v.GetLatest(It.IsAny<string>())).ReturnsAsync(new DefinitionVersionLog("x", "global", 7, null));
            await Sut.Handle(new UpdateDefinitionCommand("d1", new UpdateDefinitionDTO { Description = "Balance patch" }));
            publisher.Verify(p => p.PublishDeltaAsync(It.Is<DefinitionDeltaDTO>(d => d.BaseVersion == 7 && d.Version == 8), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task UTCID03_N_CustomKey_VersionedSeparately()
        {
            versions.Setup(v => v.GetLatest("room")).ReturnsAsync(new DefinitionVersionLog("x", "room", 2, null));
            await Sut.Handle(new UpdateDefinitionCommand("d1", new UpdateDefinitionDTO { Key = "room" }));
            versions.Verify(v => v.AddAsync(It.Is<DefinitionVersionLog>(l => l.Key == "room" && l.Version == 3)), Times.Once);
        }

        [Fact]
        public async Task UTCID04_N_AnyPublish_SavesBeforePublishing()
        {
            var order = new List<string>();
            f.Uow.Setup(u => u.CommitAsync()).Callback(() => order.Add("save")).ReturnsAsync(1);
            publisher.Setup(p => p.PublishDeltaAsync(It.IsAny<DefinitionDeltaDTO>(), It.IsAny<CancellationToken>())).Callback(() => order.Add("publish")).Returns(Task.CompletedTask);
            await Sut.Handle(new UpdateDefinitionCommand("d1", new UpdateDefinitionDTO()));
            Assert.Equal(new[] { "save", "publish" }, order);
        }

        [Fact]
        public async Task UTCID05_N_ChangedRoomAndAllItems_SendsOnlyThose()
        {
            changes.Setup(c => c.GetPendingAsync()).ReturnsAsync(new List<DefinitionChange>
            {
                new(DefinitionChange.Room, "forest"),
                new(DefinitionChange.Room, "forest"),
                new(DefinitionChange.Item, DefinitionChange.All),
            });

            await Sut.Handle(new UpdateDefinitionCommand("d1", new UpdateDefinitionDTO()));

            publisher.Verify(p => p.PublishDeltaAsync(It.Is<DefinitionDeltaDTO>(d =>
                d.RoomIDs.SequenceEqual(new[] { "forest" }) && !d.FullRooms &&
                d.FullItems && d.ItemIDs.Count == 0 &&
                d.EntityIDs.Count == 0 && !d.FullEntities && !d.FullLocales), It.IsAny<CancellationToken>()), Times.Once);
            changes.Verify(c => c.DeleteUpToAsync(It.IsAny<long>()), Times.Once);
        }

        [Fact]
        public async Task UTCID06_N_NoChanges_PublishesEmptyDeltaAndDeletesNothing()
        {
            await Sut.Handle(new UpdateDefinitionCommand("d1", new UpdateDefinitionDTO()));

            publisher.Verify(p => p.PublishDeltaAsync(It.Is<DefinitionDeltaDTO>(d =>
                d.RoomIDs.Count == 0 && d.ItemIDs.Count == 0 && !d.FullLocales), It.IsAny<CancellationToken>()), Times.Once);
            changes.Verify(c => c.DeleteUpToAsync(It.IsAny<long>()), Times.Never);
        }
    }
}
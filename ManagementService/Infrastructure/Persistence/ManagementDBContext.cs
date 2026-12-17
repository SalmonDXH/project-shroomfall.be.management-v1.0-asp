using Contract.Enum.MetaDomain.Item;
using Domain;
using Domain.EntityDomain;
using Domain.EntityDomain.Component;
using Domain.IdentityDomain;
using Domain.LocalizationDomain;
using Domain.MetaDomain;
using Domain.ModerationDomain;
using Domain.WorldDomain;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Infrastructure.Persistence
{
    public class ManagementDBContext : DbContext
    {
        #region Attributes
        #endregion

        #region Properties
        public DbSet<AIDefinition> AIDefinitions { get; set; }
        public DbSet<AppearanceDefinition> AppearanceDefinitions { get; set; }
        public DbSet<CollisionDefinition> CollisionDefinitions { get; set; }
        public DbSet<CharacteristicDefinition> CharacteristicDefinitions { get; set; }
        public DbSet<InventoryDefinition> InventoryDefinitions { get; set; }
        public DbSet<LifetimeDefinition> LifetimeDefinitions { get; set; }
        public DbSet<ProjectileDefinition> ProjectileDefinitions { get; set; }
        public DbSet<TriggeredEffectDefinition> TriggeredEffectDefinitions { get; set; }
        public DbSet<EntityDefinition> EntityDefinitions { get; set; }

        public DbSet<User> Users { get; set; }
        public DbSet<UserTransaction> UserTransactions { get; set; }
        public DbSet<PlayerReport> PlayerReports { get; set; }

        public DbSet<Locale> Locales { get; set; }
        public DbSet<LocalizationEntry> LocalizationEntries { get; set; }

        public DbSet<CurrencyBundleDefinition> CurrencyBundleDefinitions { get; set; }
        public DbSet<EffectDefinition> EffectDefinitions { get; set; }
        public DbSet<ItemDefinition> ItemDefinitions { get; set; }

        public DbSet<RoomDefinition> RoomDefinitions { get; set; }
        public DbSet<RunDefinition> RunDefinitions { get; set; }
        public DbSet<RunLevel> RunLevels { get; set; }

        public DbSet<DefinitionVersionLog> DefinitionVersionLogs { get; set; }
        public DbSet<DefinitionChange> DefinitionChanges { get; set; }
        #endregion

        public ManagementDBContext(DbContextOptions<ManagementDBContext> options) : base(options) { }

        #region Methods
        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            DefinitionChangeCollector.AddMarkers(this);
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            DefinitionChangeCollector.AddMarkers(this);
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            #region Entity Domain
            modelBuilder.Entity<AIDefinition>(entity =>
            {
                // ─────────────────────────────
                // Table
                // ─────────────────────────────
                entity.ToTable("AIDefinitions");

                // ─────────────────────────────
                // Primary Key
                // ─────────────────────────────
                entity.HasKey(x => x.ID);

                // ─────────────────────────────
                // Properties
                // ─────────────────────────────
                entity.Property(x => x.EntityDefinitionID)
                    .IsRequired();
                entity.Property(x => x.LeashDistance)
                    .IsRequired();
                entity.Property(x => x.AggroRadius)
                    .IsRequired();
                entity.Property(x => x.ThinkInterval)
                    .IsRequired();
                entity.Property(x => x.IsAIControlled)
                    .IsRequired();
                entity.Property(x => x.EquippedItemDefinitionID)
                    .IsRequired();
                entity.Property(x => x.AttackRange)
                    .IsRequired();
                entity.Property(x => x.IsBoss)
                    .IsRequired()
                    .HasDefaultValue(false);
                entity.Property(x => x.ExperienceReward)
                    .IsRequired()
                    .HasDefaultValue(0f);

                // ─────────────────────────────
                // Indexes
                // ─────────────────────────────
                entity.HasIndex(x => x.EntityDefinitionID)
                    .IsUnique();

                entity.HasIndex(x => x.IsAIControlled);
            });

            modelBuilder.Entity<AppearanceDefinition>(entity =>
            {
                // ─────────────────────────────
                // Table
                // ─────────────────────────────
                entity.ToTable("AppearanceDefinitions");

                // ─────────────────────────────
                // Primary Key
                // ─────────────────────────────
                entity.HasKey(x => x.ID);

                // ─────────────────────────────
                // Properties
                // ─────────────────────────────
                entity.Property(x => x.EntityDefinitionID)
                    .IsRequired();
                entity.Property(x => x.SkinID)
                    .IsRequired();
                entity.OwnsOne(x => x.SkinColor, skin =>
                {
                    skin.Property(x => x.H)
                        .IsRequired();
                    skin.Property(x => x.S)
                        .IsRequired();
                    skin.Property(x => x.V)
                        .IsRequired();
                });

                // ─────────────────────────────
                // Indexes
                // ─────────────────────────────
                entity.HasIndex(x => x.SkinID);
                entity.HasIndex(x => x.EntityDefinitionID).IsUnique();
            });

            modelBuilder.Entity<CollisionDefinition>(entity =>
            {
                // ─────────────────────────────
                // Table
                // ─────────────────────────────
                entity.ToTable("CollisionDefinitions");

                // ─────────────────────────────
                // Primary Key
                // ─────────────────────────────
                entity.HasKey(x => x.ID);

                // ─────────────────────────────
                // Properties
                // ─────────────────────────────
                entity.Property(x => x.EntityDefinitionID)
                    .IsRequired();
                entity.Property(x => x.CollisionRole)
                    .HasConversion<string>()
                    .IsRequired();
                entity.Property(x => x.ShapeType)
                    .HasConversion<string>()
                    .IsRequired();
                entity.Property(x => x.Width)
                    .IsRequired();
                entity.Property(x => x.Height)
                    .IsRequired();
                entity.Property(x => x.Radius)
                    .IsRequired();
                entity.Property(x => x.IsBlocking)
                    .IsRequired();
                entity.Property(x => x.Layer)
                    .HasConversion<string>()
                    .IsRequired();
                entity.Property(x => x.Mask)
                    .HasConversion<string>()
                    .IsRequired();
                entity.Property(x => x.OffsetX)
                    .IsRequired();
                entity.Property(x => x.OffsetY)
                    .IsRequired();

                // ─────────────────────────────
                // Indexes
                // ─────────────────────────────
                entity.HasIndex(x => x.ShapeType);
                entity.HasIndex(x => x.IsBlocking);
                entity.HasIndex(x => x.EntityDefinitionID).IsUnique();
            });

            modelBuilder.Entity<CharacteristicDefinition>(entity =>
            {
                // ─────────────────────────────
                // Table
                // ─────────────────────────────
                entity.ToTable("CharacteristicDefinitions");

                // ─────────────────────────────
                // Primary Key
                // ─────────────────────────────
                entity.HasKey(x => x.ID);

                // ─────────────────────────────
                // Properties
                // ─────────────────────────────
                entity.Property(x => x.EntityDefinitionID)
                    .IsRequired();

                // ─────────────────────────────
                // Relationships
                // ─────────────────────────────
                entity.HasMany(x => x.AttributeValues)
                    .WithOne(x => x.CharacteristicDefinition)
                    .HasForeignKey(x => x.CharacteristicDefinitionID)
                    .OnDelete(DeleteBehavior.Cascade);

                // ─────────────────────────────
                // Indexes
                // ─────────────────────────────
                entity.HasIndex(x => x.EntityDefinitionID).IsUnique();
            });

            modelBuilder.Entity<AttributeValue>(entity =>
            {
                // ─────────────────────────────
                // Table
                // ─────────────────────────────
                entity.ToTable("AttributeValues");

                // ─────────────────────────────
                // Primary Key
                // ─────────────────────────────
                entity.HasKey(x => x.ID);

                // ─────────────────────────────
                // Properties
                // ─────────────────────────────
                entity.Property(x => x.Type)
                    .HasConversion<string>()
                    .IsRequired();
                entity.Property(x => x.BaseValue)
                    .IsRequired();
                entity.Property(x => x.Min)
                    .IsRequired();
                entity.Property(x => x.Max)
                    .IsRequired();
                entity.Property(x => x.CharacteristicDefinitionID)
                    .IsRequired();

                // ─────────────────────────────
                // Relationships
                // ─────────────────────────────
                entity.HasOne(x => x.CharacteristicDefinition)
                    .WithMany(x => x.AttributeValues)
                    .HasForeignKey(x => x.CharacteristicDefinitionID)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(x => x.AttributeGrowthValues)
                    .WithOne(x => x.AttributeValue)
                    .HasForeignKey(x => x.AttributeValueID)
                    .OnDelete(DeleteBehavior.Cascade);

                // ─────────────────────────────
                // Indexes
                // ─────────────────────────────
                entity.HasIndex(x => x.Type);
                entity.HasIndex(x => x.CharacteristicDefinitionID);
            });

            modelBuilder.Entity<AttributeGrowthValue>(entity =>
            {
                // ─────────────────────────────
                // Table
                // ─────────────────────────────
                entity.ToTable("AttributeGrowthValues");

                // ─────────────────────────────
                // Primary Key
                // ─────────────────────────────
                entity.HasKey(x => x.ID);

                // ─────────────────────────────
                // Properties
                // ─────────────────────────────
                entity.Property(x => x.Level)
                    .IsRequired();
                entity.Property(x => x.GrowthValue)
                    .IsRequired();
                entity.Property(x => x.AttributeValueID)
                    .IsRequired();

                // ─────────────────────────────
                // Relationships
                // ─────────────────────────────
                entity.HasOne(x => x.AttributeValue)
                    .WithMany(x => x.AttributeGrowthValues)
                    .HasForeignKey(x => x.AttributeValueID)
                    .OnDelete(DeleteBehavior.Cascade);

                // ─────────────────────────────
                // Indexes
                // ─────────────────────────────
                entity.HasIndex(x => x.AttributeValueID);
                entity.HasIndex(x => new { x.AttributeValueID, x.Level })
                    .IsUnique();
            });

            modelBuilder.Entity<InventoryDefinition>(entity =>
            {
                // ─────────────────────────────
                // Table
                // ─────────────────────────────
                entity.ToTable("InventoryDefinitions");

                // ─────────────────────────────
                // Primary Key
                // ─────────────────────────────
                entity.HasKey(x => x.ID);

                // ─────────────────────────────
                // Properties
                // ─────────────────────────────
                entity.Property(x => x.EntityDefinitionID)
                    .IsRequired();
                entity.Property(x => x.SlotCount)
                    .IsRequired();
                entity.Property(x => x.AllowedItemTypes)
                    .HasConversion(
                        v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                        v => JsonSerializer.Deserialize<List<ItemType>>(v, (JsonSerializerOptions?)null) ?? new List<ItemType>()
                    )
                    .HasDefaultValue(new List<ItemType>())
                    .IsRequired();

                // ─────────────────────────────
                // Relationships
                // ─────────────────────────────
                entity.HasMany(x => x.DefaultItems)
                    .WithOne(x => x.InventoryDefinition)
                    .HasForeignKey(x => x.InventoryDefinitionID)
                    .OnDelete(DeleteBehavior.Cascade);

                // ─────────────────────────────
                // Indexes
                // ─────────────────────────────
                entity.HasIndex(x => x.EntityDefinitionID).IsUnique();
            });

            modelBuilder.Entity<InventoryEntry>(entity =>
            {
                // ─────────────────────────────
                // Table
                // ─────────────────────────────
                entity.ToTable("InventoryEntries");

                // ─────────────────────────────
                // Primary Key
                // ─────────────────────────────
                entity.HasKey(x => x.ID);

                // ─────────────────────────────
                // Properties
                // ─────────────────────────────
                entity.Property(x => x.DefinitionID)
                    .IsRequired();
                entity.Property(x => x.Amount)
                    .IsRequired();
                entity.Property(x => x.Quality)
                    .HasConversion<string>()
                    .IsRequired();
                entity.Property(x => x.InventoryDefinitionID)
                    .IsRequired();

                // ─────────────────────────────
                // Relationships
                // ─────────────────────────────
                entity.HasOne(x => x.InventoryDefinition)
                    .WithMany(x => x.DefaultItems)
                    .HasForeignKey(x => x.InventoryDefinitionID)
                    .OnDelete(DeleteBehavior.Cascade);

                // ─────────────────────────────
                // Indexes
                // ─────────────────────────────
                entity.HasIndex(x => x.InventoryDefinitionID);
                entity.HasIndex(x => x.DefinitionID);
            });

            modelBuilder.Entity<LifetimeDefinition>(entity =>
            {
                // ─────────────────────────────
                // Table
                // ─────────────────────────────
                entity.ToTable("LifetimeDefinitions");

                // ─────────────────────────────
                // Primary Key
                // ─────────────────────────────
                entity.HasKey(x => x.ID);

                // ─────────────────────────────
                // Properties
                // ─────────────────────────────
                entity.Property(x => x.EntityDefinitionID)
                    .IsRequired();
                entity.Property(x => x.Duration)
                    .IsRequired();

                // ─────────────────────────────
                // Indexes
                // ─────────────────────────────
                entity.HasIndex(x => x.Duration);
                entity.HasIndex(x => x.EntityDefinitionID).IsUnique();
            });

            modelBuilder.Entity<ProjectileDefinition>(entity =>
            {
                // ─────────────────────────────
                // Table
                // ─────────────────────────────
                entity.ToTable("ProjectileDefinitions");

                // ─────────────────────────────
                // Primary Key
                // ─────────────────────────────
                entity.HasKey(x => x.ID);

                // ─────────────────────────────
                // Properties
                // ─────────────────────────────
                entity.Property(x => x.EntityDefinitionID)
                    .IsRequired();
                entity.Property(x => x.Velocity)
                    .IsRequired();
                entity.Property(x => x.OnImpactSpawnEntityDefinitionID)
                    .IsRequired(false);

                // ─────────────────────────────
                // Indexes
                // ─────────────────────────────
                entity.HasIndex(x => x.Velocity);
                entity.HasIndex(x => x.EntityDefinitionID).IsUnique();
            });

            modelBuilder.Entity<TriggeredEffectDefinition>(entity =>
            {
                // ─────────────────────────────
                // Table
                // ─────────────────────────────
                entity.ToTable("TriggeredEffectDefinitions");

                // ─────────────────────────────
                // Primary Key
                // ─────────────────────────────
                entity.HasKey(x => x.ID);

                // ─────────────────────────────
                // Properties
                // ─────────────────────────────
                entity.Property(x => x.EntityDefinitionID)
                    .IsRequired();
                entity.Property(x => x.EffectDefinitionIDs)
                    .HasConversion(
                        v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                        v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new List<string>()
                    )
                    .IsRequired();

                // ─────────────────────────────
                // Indexes
                // ─────────────────────────────
                entity.HasIndex(x => x.EntityDefinitionID).IsUnique();
            });

            modelBuilder.Entity<EntityDefinition>(entity =>
            {
                // ─────────────────────────────
                // Table
                // ─────────────────────────────
                entity.ToTable("EntityDefinitions");

                // ─────────────────────────────
                // Primary Key
                // ─────────────────────────────
                entity.HasKey(x => x.ID);

                // ─────────────────────────────
                // Properties
                // ─────────────────────────────
                entity.Property(x => x.Type)
                    .HasConversion<string>()
                    .IsRequired();
                entity.OwnsOne(x => x.Presentation, presentation =>
                {
                    presentation.OwnsOne(x => x.LocalizedText, localization =>
                    {
                        localization.Property(x => x.NameKey)
                            .IsRequired();
                        localization.Property(x => x.DescriptionKey)
                            .IsRequired();
                    });
                    presentation.Property(x => x.IconID)
                        .IsRequired(false);
                });
            });
            #endregion

            #region Identity Domain
            modelBuilder.Entity<User>(entity =>
            {
                // ─────────────────────────────
                // Table
                // ─────────────────────────────
                entity.ToTable("Users");

                // ─────────────────────────────
                // Primary Key
                // ─────────────────────────────
                entity.HasKey(e => e.ID);

                // ─────────────────────────────
                // Properties
                // ─────────────────────────────
                entity.Property(e => e.Role)
                    .HasConversion<string>()
                    .IsRequired();
                entity.Property(e => e.Name)
                    .IsRequired();
                entity.Property(e => e.Dob)
                    .IsRequired(false);
                entity.Property(e => e.Gender)
                    .HasConversion<string>()
                    .IsRequired(false);
                entity.Property(e => e.Email)
                    .IsRequired(false);
                entity.Property(e => e.PasswordHash)
                    .IsRequired(false);
                entity.Property(e => e.GoogleID)
                    .IsRequired(false);
                entity.Property(e => e.RefreshToken)
                    .IsRequired(false);
                entity.Property(e => e.RefreshTokenExpiry)
                    .IsRequired(false);
                entity.Property(e => e.CreatedAt)
                    .IsRequired()
                    .HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.LastLogin)
                    .IsRequired();
                entity.Property(e => e.IsActive)
                    .IsRequired()
                    .HasDefaultValue(true);
                entity.Property(e => e.DeactivationReason)
                    .HasMaxLength(500)
                    .IsRequired(false);

                // ─────────────────────────────
                // Indexes
                // ─────────────────────────────
                entity.HasIndex(e => e.Email)
                    .IsUnique()
                    .HasFilter("[Email] IS NOT NULL");
                entity.HasIndex(e => e.GoogleID)
                    .IsUnique()
                    .HasFilter("[GoogleID] IS NOT NULL");
            });

            modelBuilder.Entity<UserTransaction>(entity =>
            {
                // ─────────────────────────────
                // Table
                // ─────────────────────────────
                entity.ToTable("UserTransactions");

                // ─────────────────────────────
                // Primary Key
                // ─────────────────────────────
                entity.HasKey(x => x.ID);

                // ─────────────────────────────
                // Properties
                // ─────────────────────────────
                entity.Property(x => x.ID)
                    .ValueGeneratedOnAdd();
                entity.Property(x => x.OrderCode)
                    .IsRequired();
                entity.Property(x => x.PaymentLinkID)
                    .IsRequired(false);
                entity.Property(x => x.Status)
                    .HasConversion<string>()
                    .IsRequired();
                entity.Property(x => x.UserID)
                    .IsRequired();
                entity.Property(x => x.CurrencyBundleDefinitionID)
                    .IsRequired();
                entity.Property(x => x.Amount)
                    .IsRequired();
                entity.Property(x => x.Price)
                    .HasPrecision(18, 2)
                    .IsRequired();
                entity.Property(x => x.CreatedAt)
                    .IsRequired();

                // ─────────────────────────────
                // Relationships
                // ─────────────────────────────
                entity.HasOne(x => x.User)
                    .WithMany(x => x.Transactions)
                    .HasForeignKey(x => x.UserID)
                    .OnDelete(DeleteBehavior.Cascade);

                // ─────────────────────────────
                // Indexes
                // ─────────────────────────────
                entity.HasIndex(x => x.UserID);
                entity.HasIndex(x => x.OrderCode)
                    .IsUnique();
                entity.HasIndex(x => x.Status); // Retry job looks up Paid-but-not-Credited rows
            });
            #endregion

            #region Localization Domain
            modelBuilder.Entity<Locale>(entity =>
            {
                // ─────────────────────────────
                // Table
                // ─────────────────────────────
                entity.ToTable("Locales");

                // ─────────────────────────────
                // Primary Key
                // ─────────────────────────────
                entity.HasKey(x => x.Code);

                // ─────────────────────────────
                // Properties
                // ─────────────────────────────
                entity.Property(x => x.Name)
                    .IsRequired();
                entity.Property(x => x.IsDefault)
                    .IsRequired();
                entity.Property(x => x.IsEnabled)
                    .IsRequired();

                // ─────────────────────────────
                // Indexes
                // ─────────────────────────────
                entity.HasIndex(x => x.Code);
                entity.HasIndex(x => x.IsEnabled);
            });

            modelBuilder.Entity<LocalizationEntry>(entity =>
            {
                // ─────────────────────────────
                // Table
                // ─────────────────────────────
                entity.ToTable("LocalizationEntries");

                // ─────────────────────────────
                // Primary Key
                // ─────────────────────────────
                entity.HasKey(x => x.ID);

                // ─────────────────────────────
                // Properties
                // ─────────────────────────────
                entity.Property(x => x.Key)
                    .IsRequired();
                entity.Property(x => x.Value)
                    .IsRequired();
                entity.Property(x => x.Description)
                    .IsRequired(false);
                entity.Property(x => x.Version)
                    .IsRequired();
                entity.Property(x => x.CreatedAt)
                    .IsRequired();
                entity.Property(x => x.UpdatedAt)
                    .IsRequired();
                entity.Property(x => x.IsDeleted)
                    .IsRequired();
                entity.Property(x => x.LocaleCode)
                    .IsRequired();

                // ─────────────────────────────
                // Relationships
                // ─────────────────────────────
                entity.HasOne(x => x.Locale)
                    .WithMany(x => x.LocalizationEntries)
                    .HasForeignKey(x => x.LocaleCode);

                // ─────────────────────────────
                // Indexes
                // ─────────────────────────────
                entity.HasIndex(x => new { x.Key, x.LocaleCode })
                    .IsUnique();
                entity.HasIndex(x => x.LocaleCode);
                entity.HasIndex(x => x.Key);
            });
            #endregion

            #region Meta Domain
            modelBuilder.Entity<CurrencyBundleDefinition>(entity =>
            {
                // ─────────────────────────────
                // Table
                // ─────────────────────────────
                entity.ToTable("CurrencyBundleDefinitions");

                // ─────────────────────────────
                // Primary Key
                // ─────────────────────────────
                entity.HasKey(x => x.ID);

                // ─────────────────────────────
                // Properties
                // ─────────────────────────────
                entity.Property(x => x.Amount)
                    .IsRequired();
                entity.Property(x => x.Price)
                    .HasPrecision(18, 2)
                    .IsRequired();
                entity.Property(x => x.Type)
                    .HasConversion<string>()
                    .IsRequired();
                entity.Property(x => x.CreatedAt)
                    .IsRequired();
                entity.Property(x => x.ExpiredAt)
                    .IsRequired();
            });

            modelBuilder.Entity<EffectDefinition>(entity =>
            {
                // ─────────────────────────────
                // Table
                // ─────────────────────────────
                entity.ToTable("EffectDefinitions");

                // ─────────────────────────────
                // Primary Key
                // ─────────────────────────────
                entity.HasKey(x => x.ID);

                // ─────────────────────────────
                // Properties
                // ─────────────────────────────
                entity.Property(x => x.Type)
                    .HasConversion<string>()
                    .IsRequired();

                entity.Property(x => x.AttributeType)
                    .HasConversion<string>()
                    .IsRequired();

                entity.Property(x => x.Value)
                    .IsRequired();

                entity.Property(x => x.Duration)
                    .IsRequired(false);

                entity.Property(x => x.Interval)
                    .IsRequired(false);

                // ─────────────────────────────
                // Owned Types (Presentation & Localization Matrix)
                // ─────────────────────────────
                entity.OwnsOne(x => x.Presentation, presentation =>
                {
                    presentation.OwnsOne(x => x.LocalizedText, localization =>
                    {
                        localization.Property(x => x.NameKey)
                            .IsRequired();
                        localization.Property(x => x.DescriptionKey)
                            .IsRequired();
                    });

                    presentation.Property(x => x.IconID)
                        .IsRequired(false);
                });

                // ─────────────────────────────
                // Indexes
                // ─────────────────────────────
                entity.HasIndex(x => x.Type);
                entity.HasIndex(x => x.AttributeType);
            });

            modelBuilder.Entity<ItemDefinition>(entity =>
            {
                // ─────────────────────────────
                // Table
                // ─────────────────────────────
                entity.ToTable("ItemDefinitions");

                // ─────────────────────────────
                // Primary Key
                // ─────────────────────────────
                entity.HasKey(x => x.ID);

                // ─────────────────────────────
                // Properties
                // ─────────────────────────────
                entity.Property(x => x.Type)
                    .HasConversion<string>()
                    .IsRequired();
                entity.Property(x => x.Category)
                    .HasConversion<string>()
                    .IsRequired();
                entity.Property(x => x.MaxStack)
                    .IsRequired(false);
                entity.Property(x => x.MaxDurability)
                    .IsRequired(false);
                entity.Property(x => x.Cooldown)
                    .IsRequired(false);
                entity.Property(x => x.EnergyConsume)
                    .IsRequired(false);
                entity.Property(x => x.TriggeredAction)
                    .HasConversion<string>()
                    .IsRequired(false);

                entity.OwnsOne(x => x.Presentation, presentation =>
                {
                    presentation.OwnsOne(x => x.LocalizedText, localization =>
                    {
                        localization.Property(x => x.NameKey)
                            .IsRequired();
                        localization.Property(x => x.DescriptionKey)
                            .IsRequired();
                    });
                    presentation.Property(x => x.IconID)
                        .IsRequired(false);
                });

                // ─────────────────────────────
                // Owned Types (Configurations)
                // ─────────────────────────────
                entity.OwnsOne(x => x.ConsumableConfig, consumable =>
                {
                    consumable.ToJson();
                    consumable.Property(x => x.EffectDefinitionIDs)
                        .IsRequired();
                });
                entity.Navigation(x => x.ConsumableConfig)
                    .IsRequired(false);


                entity.OwnsOne(x => x.EquippableConfig, equip =>
                {
                    equip.ToJson();
                    equip.Property(x => x.Slot)
                        .HasConversion<string>()
                        .IsRequired();
                    equip.Property(x => x.EffectDefinitionIDs)
                        .IsRequired();
                });
                entity.Navigation(x => x.EquippableConfig)
                    .IsRequired(false);


                entity.OwnsOne(x => x.PlaceableConfig, placeable =>
                {
                    placeable.Property(x => x.EntityDefinitionID)
                        .IsRequired();
                });
                entity.Navigation(x => x.PlaceableConfig)
                    .IsRequired(false);


                entity.OwnsOne(x => x.RangedConfig, ranged =>
                {
                    ranged.Property(x => x.EntityDefinitionID)
                        .IsRequired();
                });
                entity.Navigation(x => x.RangedConfig)
                    .IsRequired(false);


                entity.OwnsOne(x => x.MeleeConfig, melee =>
                {
                    melee.Property(x => x.EntityDefinitionID)
                        .IsRequired();
                });
                entity.Navigation(x => x.MeleeConfig)
                    .IsRequired(false);

                entity.OwnsOne(x => x.TradingConfig, trading =>
                {
                    trading.Property(x => x.Price)
                        .IsRequired();
                });
                entity.Navigation(x => x.TradingConfig)
                    .IsRequired(false);

                // Nested steps and materials are small, read-only design data: one JSON column, null = not upgradable
                entity.Property(x => x.UpgradeConfig)
                    .HasConversion(
                        v => v == null ? null : JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                        v => v == null ? null : JsonSerializer.Deserialize<UpgradeConfig>(v, (JsonSerializerOptions?)null))
                    .IsRequired(false);

                entity.OwnsOne(x => x.CostConfig, cost =>
                {
                    cost.Property(x => x.Method)
                        .HasConversion<string>()
                        .IsRequired();
                });

                // ─────────────────────────────
                // Indexes
                // ─────────────────────────────
                entity.HasIndex(x => x.Type);
                entity.HasIndex(x => x.Category);
            });

            modelBuilder.Entity<RequiredMaterial>(entity =>
            {
                entity.ToTable("RequiredMaterials");

                entity.HasKey(x => new
                {
                    x.ItemDefinitionID,
                    x.MaterialItemDefinitionID
                });

                entity.Property(x => x.Quantity)
                    .IsRequired();

                entity.HasOne<ItemDefinition>()
                    .WithMany(x => x.RequiredMaterials)
                    .HasForeignKey(x => x.ItemDefinitionID)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne<ItemDefinition>()
                    .WithMany()
                    .HasForeignKey(x => x.MaterialItemDefinitionID)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            #endregion

            #region World Domain
            modelBuilder.Entity<RoomDefinition>(entity =>
            {
                // ─────────────────────────────
                // Table
                // ─────────────────────────────
                entity.ToTable("RoomDefinitions");

                // ─────────────────────────────
                // Primary Key
                // ─────────────────────────────
                entity.HasKey(x => x.ID);

                // ─────────────────────────────
                // Properties
                // ─────────────────────────────
                entity.Property(x => x.Type)
                    .HasConversion<string>()
                    .IsRequired();
                entity.OwnsOne(x => x.Presentation, presentation =>
                {
                    presentation.OwnsOne(x => x.LocalizedText, localization =>
                    {
                        localization.Property(x => x.NameKey)
                            .IsRequired();
                        localization.Property(x => x.DescriptionKey)
                            .IsRequired();
                    });
                    presentation.Property(x => x.IconID)
                        .IsRequired(false);
                });

                // ─────────────────────────────
                // Relationships
                // ─────────────────────────────
                entity.HasMany(x => x.Cells)
                    .WithOne(x => x.RoomDefinition)
                    .HasForeignKey(x => x.RoomDefinitionID)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(x => x.EntitySpawnRules)
                    .WithOne(x => x.RoomDefinition)
                    .HasForeignKey(x => x.RoomDefinitionID)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<RunDefinition>(entity =>
            {
                entity.ToTable("RunDefinitions");
                entity.HasKey(x => x.ID);

                entity.HasMany(x => x.Levels)
                    .WithOne(x => x.RunDefinition)
                    .HasForeignKey(x => x.RunDefinitionID)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<RunLevel>(entity =>
            {
                entity.ToTable("RunLevels");

                // One row per room playable at a level: a level with several rooms picks one at random
                entity.HasKey(x => new { x.RunDefinitionID, x.LevelNumber, x.RoomDefinitionID });

                entity.Property(x => x.LevelNumber)
                    .IsRequired();

                entity.HasOne(x => x.RoomDefinition)
                    .WithMany()
                    .HasForeignKey(x => x.RoomDefinitionID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(x => x.RoomDefinitionID);
            });

            modelBuilder.Entity<Cell>(entity =>
            {
                // ─────────────────────────────
                // Table
                // ─────────────────────────────
                entity.ToTable("Cells");

                // ─────────────────────────────
                // Primary Key
                // ─────────────────────────────
                entity.HasKey(x => new { x.RoomDefinitionID, x.X, x.Y, x.Z });

                // ─────────────────────────────
                // Properties
                // ─────────────────────────────
                entity.Property(x => x.Type)
                    .HasConversion<string>()
                    .IsRequired();

                // ─────────────────────────────
                // Relationships
                // ─────────────────────────────
                entity.HasOne(x => x.RoomDefinition)
                    .WithMany(r => r.Cells)
                    .HasForeignKey(x => x.RoomDefinitionID)
                    .OnDelete(DeleteBehavior.Cascade);

                // ─────────────────────────────
                // Indexes
                // ─────────────────────────────
                entity.HasIndex(x => new { x.RoomDefinitionID, x.X, x.Y, x.Z })
                    .IsUnique();
            });

            modelBuilder.Entity<EntitySpawnRule>(entity =>
            {
                // ─────────────────────────────
                // Table
                // ─────────────────────────────
                entity.ToTable("EntitySpawnRules");

                // ─────────────────────────────
                // Primary Key
                // ─────────────────────────────
                entity.HasKey(x => x.ID);

                // ─────────────────────────────
                // Properties
                // ─────────────────────────────
                entity.Property(x => x.Type)
                    .HasConversion<string>()
                    .IsRequired();
                entity.Property(x => x.MinX)
                    .IsRequired();
                entity.Property(x => x.MinY)
                    .IsRequired();
                entity.Property(x => x.MaxX)
                    .IsRequired();
                entity.Property(x => x.MaxY)
                    .IsRequired();
                entity.Property(x => x.MinCount)
                    .IsRequired();
                entity.Property(x => x.MaxCount)
                    .IsRequired();
                entity.Property(x => x.RoomDefinitionID)
                    .IsRequired();
                entity.Property(x => x.EntityDefinitionID)
                    .IsRequired();
                entity.Property(x => x.FromRoomDefinitionID);

                // ─────────────────────────────
                // Relationships
                // ─────────────────────────────
                entity.HasOne(x => x.RoomDefinition)
                    .WithMany(r => r.EntitySpawnRules)
                    .HasForeignKey(x => x.RoomDefinitionID)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(x => x.EntityDefinition)
                    .WithMany()
                    .HasForeignKey(x => x.EntityDefinitionID)
                    .OnDelete(DeleteBehavior.Cascade);

                // ─────────────────────────────
                // Indexes
                // ─────────────────────────────
                entity.HasIndex(x => x.RoomDefinitionID);
                entity.HasIndex(x => x.EntityDefinitionID);
            });
            #endregion

            #region Global
            modelBuilder.Entity<DefinitionVersionLog>(entity =>
            {
                // ─────────────────────────────
                // Table
                // ─────────────────────────────
                entity.ToTable("DefinitionVersionLogs");

                // ─────────────────────────────
                // Primary Key
                // ─────────────────────────────
                entity.HasKey(x => x.ID);

                // ─────────────────────────────
                // Properties
                // ─────────────────────────────
                entity.Property(x => x.Key)
                    .HasMaxLength(50)
                    .IsRequired();
                entity.Property(x => x.Version)
                    .IsRequired();
                entity.Property(x => x.Description)
                    .HasMaxLength(500);
                entity.Property(x => x.CreatedAt)
                    .IsRequired();

                // ─────────────────────────────
                // Indexes
                // ─────────────────────────────
                entity.HasIndex(x => new { x.Key, x.Version });
                entity.HasIndex(x => x.CreatedAt);
                entity.HasIndex(x => new { x.Key, x.Version })
                    .IsUnique();
            });

            modelBuilder.Entity<DefinitionChange>(entity =>
            {
                entity.ToTable("DefinitionChanges");
                entity.HasKey(x => x.ID);
                entity.Property(x => x.ID)
                    .ValueGeneratedOnAdd();
                entity.Property(x => x.Category)
                    .HasMaxLength(20)
                    .IsRequired();
                entity.Property(x => x.RootID)
                    .HasMaxLength(200)
                    .IsRequired();
                entity.Property(x => x.ChangedAt)
                    .IsRequired();
            });
            #endregion

            #region Moderation Domain
            modelBuilder.Entity<PlayerReport>(entity =>
            {
                // ─────────────────────────────
                // Table
                // ─────────────────────────────
                entity.ToTable("PlayerReports");

                // ─────────────────────────────
                // Primary Key
                // ─────────────────────────────
                entity.HasKey(x => x.ID);

                // ─────────────────────────────
                // Properties
                // ─────────────────────────────
                entity.Property(x => x.ID)
                    .ValueGeneratedOnAdd();
                entity.Property(x => x.ReporterUserID)
                    .IsRequired();
                entity.Property(x => x.TargetUserID)
                    .IsRequired();
                entity.Property(x => x.TargetPlayerInstanceID)
                    .IsRequired();
                entity.Property(x => x.Description)
                    .HasMaxLength(PlayerReport.MaxDescriptionLength)
                    .IsRequired();
                entity.Property(x => x.Status)
                    .HasConversion<string>()
                    .IsRequired();
                entity.Property(x => x.DiscordMessageID)
                    .HasConversion<long?>() // SQL Server has no unsigned 64-bit type; Discord IDs fit in a signed long
                    .IsRequired(false);
                entity.Property(x => x.ResolvedBy)
                    .HasMaxLength(100)
                    .IsRequired(false);
                entity.Property(x => x.ResolutionNote)
                    .HasMaxLength(PlayerReport.MaxNoteLength)
                    .IsRequired(false);
                entity.Property(x => x.CreatedAt)
                    .IsRequired();
                entity.Property(x => x.ResolvedAt)
                    .IsRequired(false);

                // ─────────────────────────────
                // Relationships
                // ─────────────────────────────
                // Two foreign keys to Users: NoAction avoids SQL Server's multiple-cascade-path error
                entity.HasOne<User>()
                    .WithMany()
                    .HasForeignKey(x => x.ReporterUserID)
                    .OnDelete(DeleteBehavior.NoAction);
                entity.HasOne<User>()
                    .WithMany()
                    .HasForeignKey(x => x.TargetUserID)
                    .OnDelete(DeleteBehavior.NoAction);

                // ─────────────────────────────
                // Indexes
                // ─────────────────────────────
                entity.HasIndex(x => new { x.ReporterUserID, x.Status });
                entity.HasIndex(x => x.TargetUserID);
            });
            #endregion
        }
        #endregion
    }
}
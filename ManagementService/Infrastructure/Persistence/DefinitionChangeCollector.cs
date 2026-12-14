using Domain;
using Domain.Abstraction;
using Domain.EntityDomain;
using Domain.EntityDomain.Component;
using Domain.LocalizationDomain;
using Domain.MetaDomain;
using Domain.WorldDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Infrastructure.Persistence
{
    public static class DefinitionChangeCollector
    {
        #region Methods
        public static void AddMarkers(
            ManagementDBContext context)
        {
            var markers = context.ChangeTracker.Entries()
                .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
                .Where(e => e.Entity is not DefinitionChange)
                .Select(e => Resolve(context, e))
                .Where(m => m != null)
                .Select(m => m!.Value)
                .Distinct()
                .ToList();

            foreach (var (category, rootId) in markers)
                context.Set<DefinitionChange>().Add(new DefinitionChange(category, rootId));
        }

        private static (string Category, string RootId)? Resolve(
            ManagementDBContext context,
            EntityEntry entry)
        {
            switch (entry.Entity)
            {
                case EntityDefinition e: return (DefinitionChange.Entity, e.ID);
                case ComponentDefinition c: return (DefinitionChange.Entity, c.EntityDefinitionID);
                case AttributeValue a: return EntityOfCharacteristic(context, a.CharacteristicDefinitionID);
                case AttributeGrowthValue g: return EntityOfCharacteristic(context, CharacteristicOfAttribute(context, g.AttributeValueID));
                case InventoryEntry i: return EntityOfComponent<InventoryDefinition>(context, i.InventoryDefinitionID);

                case ItemDefinition i: return (DefinitionChange.Item, i.ID);
                case RequiredMaterial r: return (DefinitionChange.Item, r.ItemDefinitionID);
                case EffectDefinition e: return (DefinitionChange.Effect, e.ID);

                case RoomDefinition r: return (DefinitionChange.Room, r.ID);
                case Cell c: return (DefinitionChange.Room, c.RoomDefinitionID);
                case EntitySpawnRule s: return (DefinitionChange.Room, s.RoomDefinitionID);

                // Runs are small: always resent whole
                case RunDefinition or RunLevel: return (DefinitionChange.Run, DefinitionChange.All);

                // shortcut: locales always resend in full; per-entry merge when locale size makes that slow
                case Locale or LocalizationEntry: return (DefinitionChange.Locale, DefinitionChange.All);
            }

            // Owned types (presentation, configs, skin colour) are always tracked with their owner and share its key:
            // resolve the owner instead
            var ownership = entry.Metadata.FindOwnership();
            if (ownership == null)
                return null; // not a definition (users, reports, currency bundles, version logs)

            var key = entry.Property(ownership.Properties[0].Name).CurrentValue;
            var owner = context.ChangeTracker.Entries().FirstOrDefault(e =>
                e.Metadata == ownership.PrincipalEntityType &&
                Equals(e.Property(ownership.PrincipalKey.Properties[0].Name).CurrentValue, key));

            return owner == null ? null : Resolve(context, owner);
        }

        // Child rows only know their parent's Guid: look the parent up (tracked first, then database).
        // If it cannot be found, resend all entities rather than miss the change.
        private static (string, string) EntityOfCharacteristic(
            ManagementDBContext context,
            Guid? characteristicId)
        {
            return characteristicId == null
                ? (DefinitionChange.Entity, DefinitionChange.All)
                : EntityOfComponent<CharacteristicDefinition>(context, characteristicId.Value);
        }

        private static Guid? CharacteristicOfAttribute(
            ManagementDBContext context,
            Guid attributeValueId)
        {
            var tracked = context.ChangeTracker.Entries<AttributeValue>()
                .FirstOrDefault(e => e.Entity.ID == attributeValueId)?.Entity;
            if (tracked != null)
                return tracked.CharacteristicDefinitionID;

            return context.Set<AttributeValue>().AsNoTracking()
                .Where(a => a.ID == attributeValueId)
                .Select(a => (Guid?)a.CharacteristicDefinitionID)
                .FirstOrDefault();
        }

        private static (string, string) EntityOfComponent<T>(
            ManagementDBContext context,
            Guid componentId) where T : ComponentDefinition
        {
            var tracked = context.ChangeTracker.Entries<T>()
                .FirstOrDefault(e => e.Entity.ID == componentId)?.Entity;

            var entityId = tracked?.EntityDefinitionID
                ?? context.Set<T>().AsNoTracking()
                    .Where(c => c.ID == componentId)
                    .Select(c => c.EntityDefinitionID)
                    .FirstOrDefault();

            return (DefinitionChange.Entity, entityId ?? DefinitionChange.All);
        }
        #endregion
    }
}
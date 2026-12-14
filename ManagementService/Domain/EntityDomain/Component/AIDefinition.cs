using Domain.Abstraction;

namespace Domain.EntityDomain.Component
{
    public class AIDefinition : ComponentDefinition
    {
        #region Attributes
        #endregion

        #region Properties
        public float LeashDistance { get; private set; }
        public float AggroRadius { get; private set; }
        public float ThinkInterval { get; private set; }
        public bool IsAIControlled { get; private set; }
        public string EquippedItemDefinitionID { get; private set; } = string.Empty;
        public float AttackRange { get; private set; }
        public bool IsBoss { get; private set; }
        public float ExperienceReward { get; private set; }
        #endregion

        protected AIDefinition() : base() { }

        public AIDefinition(
            Guid id,
            string entityDefinitionId,
            float leashDistance,
            float aggroRadius,
            float thinkInterval,
            bool isAIControlled,
            string equippedItemDefinitionId,
            float attackRange,
            bool isBoss,
            float experienceReward) : base(id, entityDefinitionId)
        {
            LeashDistance = leashDistance;
            AggroRadius = aggroRadius;
            ThinkInterval = thinkInterval;
            IsAIControlled = isAIControlled;
            EquippedItemDefinitionID = equippedItemDefinitionId;
            AttackRange = attackRange;
            IsBoss = isBoss;
            ExperienceReward = experienceReward;
        }

        #region Methods
        #endregion
    }
}
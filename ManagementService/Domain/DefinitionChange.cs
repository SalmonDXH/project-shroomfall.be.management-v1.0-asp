namespace Domain
{
    public class DefinitionChange
    {
        #region Attributes
        public const string Entity = "Entity";
        public const string Item = "Item";
        public const string Effect = "Effect";
        public const string Room = "Room";
        public const string Locale = "Locale";
        public const string Run = "Run";

        // RootID meaning "the whole category changed": the release resends that category in full
        public const string All = "*";
        #endregion

        #region Properties
        public long ID { get; private set; }
        public string Category { get; private set; } = string.Empty;
        public string RootID { get; private set; } = string.Empty;
        public DateTime ChangedAt { get; private set; }
        #endregion

        protected DefinitionChange() { }

        public DefinitionChange(
            string category,
            string rootId)
        {
            Category = category;
            RootID = rootId;
            ChangedAt = DateTime.UtcNow;
        }

        #region Methods
        #endregion
    }
}
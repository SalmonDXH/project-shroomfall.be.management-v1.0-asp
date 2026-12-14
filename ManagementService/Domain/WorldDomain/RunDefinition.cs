namespace Domain.WorldDomain
{
    public class RunDefinition
    {
        #region Properties
        public string ID { get; private set; } = string.Empty;
        public ICollection<RunLevel> Levels { get; private set; } = new List<RunLevel>();
        #endregion

        protected RunDefinition() { }

        public RunDefinition(
            string id)
        {
            ID = id;
        }
    }

    public class RunLevel
    {
        #region Properties
        public string RunDefinitionID { get; private set; } = string.Empty;
        public int LevelNumber { get; private set; }
        public string RoomDefinitionID { get; private set; } = string.Empty;

        public RunDefinition RunDefinition { get; private set; }
        public RoomDefinition RoomDefinition { get; private set; }
        #endregion

        protected RunLevel() { }

        public RunLevel(
            string runDefinitionId,
            int levelNumber,
            string roomDefinitionId)
        {
            RunDefinitionID = runDefinitionId;
            LevelNumber = levelNumber;
            RoomDefinitionID = roomDefinitionId;
        }
    }
}

namespace Application.Feature.Report.Command
{
    public class SetPlayerActiveCommand
    {
        #region Attributes
        #endregion

        #region Properties
        public string UserID { get; }
        public bool IsActive { get; }
        public string ModeratorName { get; }
        public string? Note { get; }
        #endregion

        public SetPlayerActiveCommand(
            string userId,
            bool isActive,
            string moderatorName,
            string? note)
        {
            UserID = userId;
            IsActive = isActive;
            ModeratorName = moderatorName;
            Note = note;
        }

        #region Methods
        #endregion
    }
}
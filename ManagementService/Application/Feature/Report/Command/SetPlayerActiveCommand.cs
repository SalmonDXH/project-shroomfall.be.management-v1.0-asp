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
        // Set when an admin acts from the web portal, so they cannot change their own status
        public string? ActorUserID { get; }
        #endregion

        public SetPlayerActiveCommand(
            string userId,
            bool isActive,
            string moderatorName,
            string? note,
            string? actorUserId = null)
        {
            UserID = userId;
            IsActive = isActive;
            ModeratorName = moderatorName;
            Note = note;
            ActorUserID = actorUserId;
        }

        #region Methods
        #endregion
    }
}
namespace Application.Feature.Report.Command
{
    public class CreatePlayerReportCommand
    {
        #region Attributes
        #endregion

        #region Properties
        public string ReporterUserID { get; }
        public string TargetPlayerInstanceID { get; }
        public string Description { get; }
        public byte[] Image { get; }
        #endregion

        public CreatePlayerReportCommand(
            string reporterUserId,
            string targetPlayerInstanceId,
            string description,
            byte[] image)
        {
            ReporterUserID = reporterUserId;
            TargetPlayerInstanceID = targetPlayerInstanceId;
            Description = description;
            Image = image;
        }

        #region Methods
        #endregion
    }
}
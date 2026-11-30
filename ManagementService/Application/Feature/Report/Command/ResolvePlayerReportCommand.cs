namespace Application.Feature.Report.Command
{
    public class ResolvePlayerReportCommand
    {
        #region Attributes
        #endregion

        #region Properties
        public long ReportID { get; }
        public bool IsBan { get; }
        public string ModeratorName { get; }
        public string? Note { get; }
        #endregion

        public ResolvePlayerReportCommand(
            long reportId,
            bool isBan,
            string moderatorName,
            string? note)
        {
            ReportID = reportId;
            IsBan = isBan;
            ModeratorName = moderatorName;
            Note = note;
        }

        #region Methods
        #endregion
    }
}
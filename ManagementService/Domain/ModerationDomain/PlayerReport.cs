using Domain.DomainException;
using ResponseCode;

namespace Domain.ModerationDomain
{
    public enum PlayerReportStatus
    {
        Pending,
        Banned,
        Dismissed
    }

    public class PlayerReport
    {
        #region Attributes
        public const int MaxDescriptionLength = 1000;
        public const int MaxNoteLength = 500;
        #endregion

        #region Properties
        public long ID { get; private set; }
        public string ReporterUserID { get; private set; } = string.Empty;
        public string TargetUserID { get; private set; } = string.Empty;
        public string TargetPlayerInstanceID { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public PlayerReportStatus Status { get; private set; }
        public ulong? DiscordMessageID { get; private set; }
        public string? ResolvedBy { get; private set; }
        public string? ResolutionNote { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? ResolvedAt { get; private set; }
        #endregion

        protected PlayerReport() { }

        public PlayerReport(
            string reporterUserId,
            string targetUserId,
            string targetPlayerInstanceId,
            string description)
        {
            if (string.IsNullOrWhiteSpace(reporterUserId) || string.IsNullOrWhiteSpace(targetUserId))
                throw new BadRequest(
                    DomainCode.PlayerReportCode.InvalidUserId,
                    "Report creation failed. Reporter and target user IDs cannot be null or empty.");

            description = description?.Trim() ?? string.Empty;
            if (description.Length == 0 || description.Length > MaxDescriptionLength)
                throw new BadRequest(
                    DomainCode.PlayerReportCode.InvalidDescription,
                    $"Report creation failed for reporter '{reporterUserId}'. Description must be 1-{MaxDescriptionLength} characters. Length: {description.Length}");

            ReporterUserID = reporterUserId;
            TargetUserID = targetUserId;
            TargetPlayerInstanceID = targetPlayerInstanceId;
            Description = description;
            Status = PlayerReportStatus.Pending;
            CreatedAt = DateTime.UtcNow;
        }

        #region Methods
        public void AttachDiscordMessage(
            ulong messageId)
        {
            DiscordMessageID = messageId;
        }

        public void Resolve(
            bool isBan,
            string moderator,
            string? note)
        {
            if (Status != PlayerReportStatus.Pending)
                throw new BadRequest(
                    DomainCode.PlayerReportCode.AlreadyResolved,
                    $"Report '{ID}' was already resolved as '{Status}' by {ResolvedBy}.");

            note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
            if (note?.Length > MaxNoteLength)
                throw new BadRequest(
                    DomainCode.PlayerReportCode.InvalidNote,
                    $"Report '{ID}' resolution rejected. Note must be at most {MaxNoteLength} characters. Length: {note.Length}");

            Status = isBan ? PlayerReportStatus.Banned : PlayerReportStatus.Dismissed;
            ResolvedBy = moderator;
            ResolutionNote = note;
            ResolvedAt = DateTime.UtcNow;
        }
        #endregion
    }
}
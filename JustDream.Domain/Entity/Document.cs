using JustDream.Domain.Common;
using JustDream.Domain.Enum;
namespace JustDream.Domain.Entity
{
    public sealed class Document : AuditLogging
    {
        public int Id { get; set; }
        public int SubmissionId { get; set; }

        public DocumentType DocumentType { get; set; }
        public string StorageKey { get; set; } = string.Empty;
        public bool VisibleToInvestors { get; set; }
        public ReviewStatus Status { get; set; } = ReviewStatus.Pending;
        public string? VerifiedByUserId { get; set; }
        public DateTime? VerifiedAt { get; set; }
        public string? RejectionReason { get; set; }
        public bool IsDeleted { get; set; }
        public Submission Submission { get; set; } = default!;
    }
}

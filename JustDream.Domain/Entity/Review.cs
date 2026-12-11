using JustDream.Domain.Common;
using JustDream.Domain.Enum;

namespace JustDream.Domain.Entity
{
    public sealed class Review : AuditLogging
    {
        public int Id { get; set; }
        public int SubmissionId { get; set; }
        public string ReviewerId { get; set; } = string.Empty;
        public ReviewStatus Decision { get; set; }
        public string? Comment { get; set; }
        public bool IsDeleted { get; set; }
        public Submission Submission { get; set; } = default!;

    }
}
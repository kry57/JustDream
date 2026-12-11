using JustDream.Domain.Common;
using JustDream.Domain.Enum;

namespace JustDream.Domain.Entity
{
    public sealed class Founder : AuditLogging
    {
        public string UserId { get; set; } = string.Empty;
        public string? Bio {  get; set; }

        public ReviewStatus ReviewStatus { get; set; } = ReviewStatus.Pending; 

        public string? VerifiedByUserId { get; set; }

        public DateTime? VerifiedAt { get; set; }
        public bool IsDeleted { get; set; }

        public ICollection<Project> Projects { get; set; } = [];
    }
}

using JustDream.Domain.Common;
using JustDream.Domain.Enum;

namespace JustDream.Domain.Entity
{
    public sealed class Project : AuditLogging
    {
        public int Id { get; set; } 
        public string FounderId { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;
        public ReviewStatus Status { get; set; } = ReviewStatus.Pending;
        public bool IsDeleted { get; set; }

        public Founder Founder { get; set; } = default!;

        public ICollection<Submission> Submissions { get; set; } = [];


        public ICollection<Watchlist> Watchlists { get; set; } = [];



    }
}

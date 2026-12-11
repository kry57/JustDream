using JustDream.Domain.Common;
using JustDream.Domain.Enum;
namespace JustDream.Domain.Entity
{
    public sealed class PitchSession : AuditLogging
    {
        public int Id { get; set; } 
        public string Title { get; set; } = string.Empty;

        public DateTime ScheduledAt { get; set; }
        public SessionStatus Status { get; set; } = SessionStatus.Scheduled;
        public bool IsDeleted { get; set; }
        public ICollection<Investor> Investors{ get; set; } = [];
        public ICollection<Pitch> Pitches { get; set; } = [];
    }
}

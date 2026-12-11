using JustDream.Domain.Common;
using JustDream.Domain.Enum;

namespace JustDream.Domain.Entity
{
    public sealed  class Pitch : AuditLogging
    {
        public int Id { get; set; }
        public int PitchSessionId { get; set; }
        public int SubmissionId { get; set; }
        public int OrderNo { get; set; }
        public PitchPhase Phase { get; set; } = PitchPhase.Waiting;
        public DateTime? PhaseEndsAt { get; set; }
        public uint Version { get; set; }

        public PitchSession PitchSession { get; set; } = default!;
        public Submission Submission { get; set; } = default!;
        public bool IsDeleted { get; set; }

        public ICollection<Offer> Offers { get; set; } = [];

        public Deal? Deal { get; set; }

        public ICollection<PitchQuestion> Questions { get; set; } = [];


    }
}

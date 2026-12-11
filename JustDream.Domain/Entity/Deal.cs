using JustDream.Domain.Common;

namespace JustDream.Domain.Entity
{
    public sealed class Deal : AuditLogging
    {
        public int Id { get; set; }
        public int PitchId { get; set; }
        public int OfferId { get; set; }
        public bool IsDeleted { get; set; }
        public Pitch Pitch { get; set; } = default!;
        public Offer Offer { get; set; } = default!;

    }
}

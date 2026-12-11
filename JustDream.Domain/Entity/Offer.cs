using JustDream.Domain.Common;
using JustDream.Domain.Enum;
namespace JustDream.Domain.Entity
{
    public sealed class Offer : AuditLogging
    {
        public int Id { get; set; }
        public int PitchId { get; set; }
        public string InvestorId { get; set; } = string.Empty;
        public int? ParentOfferId { get; set; }
        public decimal Amount { get; set; }
        public decimal EquityPercent { get; set; }
        public OfferStatus Status { get; set; } = OfferStatus.Pending;
        public DateTime? ExpiresAt { get; set; }
        public bool IsDeleted { get; set; }
        public Pitch Pitch { get; set; } = default!;
        public Investor Investor { get; set; } = default!;
        public Offer? ParentOffer { get; set; }
        public ICollection<Offer> CounterOffers { get; set; } = [];

        public Deal? Deal { get; set; }

    }
}

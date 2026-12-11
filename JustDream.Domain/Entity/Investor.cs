using JustDream.Domain.Common;
using JustDream.Domain.Enum;
namespace JustDream.Domain.Entity
{
    public sealed class Investor : AuditLogging
    {
        public string UserId { get; set; } = string.Empty;

        public decimal MinTicket { get; set; } 
        public decimal MaxTicket { get; set; }
        public ReviewStatus ReviewStatus { get; set; }

        public bool IsDeleted { get; set; }
        public ICollection<PitchSession> Sessions { get; set; } = [];

        public ICollection<Offer> Offers { get; set; } = [];


        public ICollection<Watchlist> Watchlist { get; set; } = [];


        public ICollection<PitchQuestion> Questions { get; set; } = [];

    }
}

using JustDream.Domain.Common;
namespace JustDream.Domain.Entity
{
    public sealed class PitchQuestion : AuditLogging
    {
        public int Id { get; set; }
        public int PitchId { get; set; }
        public string InvestorId { get; set; } = string.Empty;
        public string Question { get; set; } = string.Empty;
        public string? Answer { get; set; }
        public DateTime? AnsweredAt { get; set; }
        public bool IsDeleted { get; set; }
        public Pitch Pitch { get; set; } = default!;
        public Investor Investor { get; set; } = default!;

    }
}

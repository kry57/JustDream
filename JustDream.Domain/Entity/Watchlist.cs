using JustDream.Domain.Common;
namespace JustDream.Domain.Entity
{
    public sealed class Watchlist : AuditLogging
    {
        public int Id { get; set; }
        public string InvestorId { get; set; } = string.Empty;
        public int ProjectId { get; set; }

        public Investor Investor { get; set; } = default!;
        public Project Project { get; set; } = default!;

        public bool IsDeleted { get; set; }
    }
}

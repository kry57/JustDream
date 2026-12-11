using JustDream.Domain.Common;
using JustDream.Domain.Enum;


namespace JustDream.Domain.Entity
{
    public sealed class Submission : AuditLogging
    {
        public int Id { get; set; } 
        public int ProjectId { get; set; }
        public int VersionNo { get; set; }
        public Stage Stage { get; set; }
        public string Problem { get; set; } = string.Empty;
        public string Solution { get; set; } = string.Empty;
        public string Market { get; set; } = string.Empty;
        public string Traction { get; set; } = string.Empty;
        public decimal AskAmount { get; set; }
        public decimal EquityPercent { get; set; }
        public DateTime? OwnershipDeclaredAt { get; set; }
        public DateTime? SubmittedAt { get; set; }

        public bool IsDeleted { get; set; }
        public Project Project { get; set; } = default!;
        public ICollection<Document> Documents { get; set; } = [];
        public ICollection<Review> Reviews { get; set; } = [];

        public ICollection<Pitch> Pitches { get; set; } = [];


    }
}
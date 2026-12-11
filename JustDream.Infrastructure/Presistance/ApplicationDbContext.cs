using JustDream.Domain.Common;
using JustDream.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace JustDream.Infrastructure.Presistance
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options , ICurrentUserService currentUserService) : IdentityDbContext<ApplicationUser>(options)
    {
        private readonly ICurrentUserService _currentUserService = currentUserService;

        public DbSet<Founder> Founders { get; set; }
        public DbSet<Investor> Investors { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Submission> Submissions { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<PitchSession> PitchSessions { get; set; }
        public DbSet<Pitch> Pitches { get; set; }
        public DbSet<Offer> Offers { get; set; }
        public DbSet<Deal> Deals { get; set; }
        public DbSet<Watchlist> Watchlists { get; set; }
        public DbSet<PitchQuestion> PitchQuestions { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(
        typeof(ApplicationDbContext).Assembly);


            var foreignKeys = builder.Model.GetEntityTypes()
                .Where(e => e.ClrType.Namespace?.StartsWith("JustDream.Domain") == true)
                .SelectMany(e => e.GetForeignKeys());

            foreach (var fk in foreignKeys)
                fk.DeleteBehavior = DeleteBehavior.Restrict;
        }
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            var userId = _currentUserService.UserId;

            foreach (var entry in ChangeTracker.Entries<AuditLogging>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedAt = now;
                        entry.Entity.CreatedBy = userId;
                        break;

                    case EntityState.Modified:
                        entry.Entity.UpdatedAt = now;
                        entry.Entity.UpdatedBy = userId;
                        break;
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }
    }
}

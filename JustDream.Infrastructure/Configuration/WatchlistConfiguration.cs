namespace JustDream.Infrastructure.Configuration
{
    public sealed class WatchlistConfiguration : IEntityTypeConfiguration<Watchlist>
    {
        public void Configure(EntityTypeBuilder<Watchlist> builder)
        {
            // props
            builder.HasKey(x => x.Id);
            builder.Property(x => x.InvestorId).IsRequired();
            builder.Property(x => x.ProjectId).IsRequired();

            // relations
            builder.HasOne(x => x.Project).WithMany(x => x.Watchlists).HasForeignKey(x => x.ProjectId);

            // index
            builder.HasIndex(x => new { x.InvestorId, x.ProjectId }).IsUnique();
        }
    }
}

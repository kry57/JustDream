using JustDream.Infrastructure.Identity;

namespace JustDream.Infrastructure.Configuration
{
    public sealed class InvestorConfiguration : IEntityTypeConfiguration<Investor>
    {
        public void Configure(EntityTypeBuilder<Investor> builder)
        {
            // props
            builder.HasKey(x => x.UserId);
            builder.Property(x => x.MinTicket).HasPrecision(18, 2).IsRequired();
            builder.Property(x => x.MaxTicket).HasPrecision(18, 2).IsRequired();
            builder.Property(x => x.ReviewStatus).HasConversion<string>().IsRequired();

            //relations
            
            builder.HasOne<ApplicationUser>().WithOne().HasForeignKey<Investor>(x => x.UserId);
            builder.HasMany(x => x.Sessions).WithMany(x => x.Investors).UsingEntity(j => j.ToTable("InvestorPitchSessions"));
            builder.HasMany(x => x.Offers).WithOne(x => x.Investor).HasForeignKey(x => x.InvestorId);
            builder.HasMany(x => x.Watchlist).WithOne(x => x.Investor).HasForeignKey(x => x.InvestorId);
            builder.HasMany(x => x.Questions).WithOne(x => x.Investor).HasForeignKey(x => x.InvestorId);

            //index
            
            builder.HasIndex(x => x.ReviewStatus);
        }
    }
}

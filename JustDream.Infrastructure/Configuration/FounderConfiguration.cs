using JustDream.Infrastructure.Identity;

namespace JustDream.Infrastructure.Configuration
{
    public sealed class FounderConfiguration : IEntityTypeConfiguration<Founder>
    {
        public void Configure(EntityTypeBuilder<Founder> builder)
        {
            builder.HasKey(x => x.UserId);
            builder.Property(x => x.ReviewStatus).HasConversion<string>().HasMaxLength(50);
            builder.HasIndex(x => x.ReviewStatus);
            builder.Property(x => x.Bio).HasMaxLength(256);

            
            builder.HasOne<ApplicationUser>().WithOne().HasForeignKey<Founder>(x => x.UserId);
                        

        }
    }
}

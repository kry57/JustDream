namespace JustDream.Infrastructure.Configuration
{
    public sealed class PitchSessionConfiguration : IEntityTypeConfiguration<PitchSession>
    {
        public void Configure(EntityTypeBuilder<PitchSession> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Title).IsRequired().HasMaxLength(50);
            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(50).IsRequired();


            //index 
            builder.HasIndex(x => x.ScheduledAt);
            builder.HasIndex(x => x.Status);

        }
    }
}

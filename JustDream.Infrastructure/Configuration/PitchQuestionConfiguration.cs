namespace JustDream.Infrastructure.Configuration
{
    public sealed class PitchQuestionConfiguration : IEntityTypeConfiguration<PitchQuestion>
    {
        public void Configure(EntityTypeBuilder<PitchQuestion> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.PitchId).IsRequired();
            builder.Property(x => x.InvestorId).IsRequired();
            builder.Property(x => x.Question).IsRequired().HasMaxLength(1000);
            builder.Property(x => x.Answer).HasMaxLength(2000);

            // relations
            builder.HasOne(x => x.Pitch).WithMany(x => x.Questions).HasForeignKey(x => x.PitchId);
        }
    }
}

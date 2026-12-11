namespace JustDream.Infrastructure.Configuration
{
    public sealed class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Decision).HasConversion<string>().IsRequired();
            builder.Property(x => x.Comment).HasMaxLength(50);
            builder.Property(x => x.ReviewerId).IsRequired();

            //relations 
            builder.HasOne(x => x.Submission).WithMany(x => x.Reviews).HasForeignKey(x => x.SubmissionId);

            //index 
            builder.HasIndex(x => new { x.SubmissionId, x.ReviewerId }).IsUnique();
        }
    }
}

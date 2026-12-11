namespace JustDream.Infrastructure.Configuration
{
    public sealed class DocumentConfiguration : IEntityTypeConfiguration<Document>
    {
        public void Configure(EntityTypeBuilder<Document> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.SubmissionId).IsRequired();
            builder.Property(x => x.DocumentType).HasConversion<string>().HasMaxLength(50).IsRequired();
            builder.Property(x => x.StorageKey).IsRequired().HasMaxLength(500);
            builder.Property(x => x.VisibleToInvestors).IsRequired();
            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(50).IsRequired();
            builder.Property(x => x.RejectionReason).HasMaxLength(500);

            // relations
            builder.HasOne(x => x.Submission).WithMany(x => x.Documents).HasForeignKey(x => x.SubmissionId);

            // index
            builder.HasIndex(x => x.Status);
        }
    }
}

namespace JustDream.Infrastructure.Configuration
{
    public sealed class SubmissionConfiguration : IEntityTypeConfiguration<Submission>
    {
        public void Configure(EntityTypeBuilder<Submission> builder)
        {

            builder.HasKey(t => t.Id);
            builder.Property(t => t.ProjectId).IsRequired();
            builder.Property(t => t.VersionNo).IsRequired();
            builder.Property(t => t.Stage).HasConversion<string>().IsRequired();
            builder.Property(t => t.Problem).IsRequired().HasMaxLength(2000);
            builder.Property(t => t.Solution).IsRequired().HasMaxLength(2000);
            builder.Property(t => t.Market).IsRequired().HasMaxLength(2000);
            builder.Property(t => t.Traction).IsRequired().HasMaxLength(2000);
            builder.Property(t => t.AskAmount).IsRequired().HasPrecision(18, 2);
            builder.Property(t => t.EquityPercent).IsRequired().HasPrecision(18, 2);

            //relations 
            builder.HasOne(x => x.Project).WithMany(x => x.Submissions).HasForeignKey(x => x.ProjectId);


            //index 
            builder.HasIndex(x => new { x.ProjectId, x.VersionNo }).IsUnique();


        }
    }
}

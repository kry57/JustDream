namespace JustDream.Infrastructure.Configuration
{
    public sealed class PitchConfiguration : IEntityTypeConfiguration<Pitch>
    {
        public void Configure(EntityTypeBuilder<Pitch> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.PitchSessionId).IsRequired();
            builder.Property(x => x.SubmissionId).IsRequired();
            builder.Property(x => x.OrderNo).IsRequired();
            builder.Property(x => x.Phase).HasConversion<string>().IsRequired();
            builder.Property(x => x.Version).IsRowVersion();



            //relations 
            builder.HasOne(x => x.PitchSession).WithMany(x => x.Pitches).HasForeignKey(x => x.PitchSessionId);
            builder.HasOne(x => x.Submission).WithMany(x => x.Pitches).HasForeignKey(x => x.SubmissionId);


            //index 
            builder.HasIndex(x => new { x.PitchSessionId, x.OrderNo }).IsUnique();
            builder.HasIndex(x => new { x.PitchSessionId, x.SubmissionId }).IsUnique();

        }
    }
}

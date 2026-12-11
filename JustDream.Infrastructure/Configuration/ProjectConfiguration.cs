namespace JustDream.Infrastructure.Configuration
{
    public sealed class  ProjectConfiguration : IEntityTypeConfiguration<Project>
    {
        public void Configure(EntityTypeBuilder<Project> builder)
        {
            //props 
            builder.HasKey(x => x.Id);
            builder.Property(x => x.FounderId).IsRequired();
            builder.Property(x => x.Title).IsRequired().HasMaxLength(50);
            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(50);


            //relations 
            builder.HasOne(x => x.Founder).WithMany(x => x.Projects).HasForeignKey(x => x.FounderId);
            

            //index 
            builder.HasIndex(x => x.FounderId);
            builder.HasIndex(x => x.Status);
        }
    }
}

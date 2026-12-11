namespace JustDream.Infrastructure.Configuration
{
    public sealed class DealConfiguration : IEntityTypeConfiguration<Deal>
    {
        public void Configure(EntityTypeBuilder<Deal> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.PitchId).IsRequired();
            builder.Property(x => x.OfferId).IsRequired();


            builder.HasOne(x => x.Pitch).WithOne(x => x.Deal).HasForeignKey<Deal>(x => x.PitchId);
            builder.HasOne(x => x.Offer).WithOne(x => x.Deal).HasForeignKey<Deal>(x => x.OfferId);
        }
    }
}

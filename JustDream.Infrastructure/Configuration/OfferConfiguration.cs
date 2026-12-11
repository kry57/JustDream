namespace JustDream.Infrastructure.Configuration
{
    public sealed class OfferConfiguration : IEntityTypeConfiguration<Offer>
    {
        public void Configure(EntityTypeBuilder<Offer> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Amount).HasPrecision(18, 2).IsRequired();
            builder.Property(x => x.EquityPercent).HasPrecision(18, 2).IsRequired();
            builder.Property(x => x.Status).HasConversion<string>().IsRequired();

            //relation
            builder.HasOne(x => x.Pitch).WithMany(x => x.Offers).HasForeignKey(x => x.PitchId);
            builder.HasOne(x => x.ParentOffer).WithMany(x => x.CounterOffers).HasForeignKey(x => x.ParentOfferId);

            //index 
            builder.HasIndex(x => new { x.PitchId, x.Status });

        }
    }
}
    
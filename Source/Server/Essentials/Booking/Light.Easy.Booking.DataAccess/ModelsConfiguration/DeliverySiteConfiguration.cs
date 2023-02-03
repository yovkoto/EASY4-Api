namespace Light.Easy.Booking.DataAccess.ModelsConfiguration
{
    using Light.Easy.Booking.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class DeliverySiteConfiguration : IEntityTypeConfiguration<DeliverySite>
    {
        public void Configure(EntityTypeBuilder<DeliverySite> builder)
        {
            builder.ToTable(nameof(DeliverySite), BookingDbContext.DefaultSchema);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();

            builder.HasOne(x => x.Order)
                   .WithOne(x => x.DeliverySite)
                   .HasForeignKey<DeliverySite>(x => x.OrderId);
        }
    }
}

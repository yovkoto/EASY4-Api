namespace Light.Easy.Booking.DataAccess.ModelsConfiguration
{
    using Light.Easy.Booking.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class OrderStateCableConfiguration : IEntityTypeConfiguration<OrderStateCable>
    {
        public void Configure(EntityTypeBuilder<OrderStateCable> builder)
        {
            builder.ToTable(nameof(OrderStateCable), BookingDbContext.DefaultSchema);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();
        }
    }
}

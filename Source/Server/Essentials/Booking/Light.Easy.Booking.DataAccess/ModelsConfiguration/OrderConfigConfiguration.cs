namespace Light.Easy.Booking.DataAccess.ModelsConfiguration
{
    using Light.Easy.Booking.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class OrderConfigConfiguration : IEntityTypeConfiguration<OrderConfig>
    {
        public void Configure(EntityTypeBuilder<OrderConfig> builder)
        {
            builder.ToTable(nameof(OrderConfig), BookingDbContext.DefaultSchema);

            builder.HasKey(x => new { x.Id, x.OrderId } );

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();

            builder.HasOne(x => x.Order)
                   .WithMany(x => x.Configs)
                   .HasForeignKey(x => x.OrderId);
        }
    }
}

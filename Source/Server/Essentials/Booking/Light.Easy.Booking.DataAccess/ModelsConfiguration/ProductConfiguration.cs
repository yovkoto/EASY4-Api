namespace Light.Easy.Booking.DataAccess.ModelsConfiguration
{
    using Light.Easy.Booking.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable(nameof(Product), BookingDbContext.DefaultSchema);

            // builder.HasKey(x => new { x.ProductId, x.OrderId });

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();
        }
    }
}

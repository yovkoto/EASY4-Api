namespace Light.Easy.Booking.DataAccess.ModelsConfiguration
{
    using Light.Easy.Shop.DataAccess;
    using Light.Easy.Shop.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable(nameof(Product), ShopDbContext.DefaultSchema).HasKey(x => x.Id);
        }
    }
}

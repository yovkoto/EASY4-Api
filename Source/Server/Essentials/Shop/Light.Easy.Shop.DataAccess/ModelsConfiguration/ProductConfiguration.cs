namespace Light.Easy.Booking.DataAccess.ModelsConfiguration
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using Light.Easy.Shop.Domain;
    using Light.Easy.Shop.DataAccess;

    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable(nameof(Product), ShopDbContext.DefaultSchema).HasKey(x => x.Id);
        }
    }
}

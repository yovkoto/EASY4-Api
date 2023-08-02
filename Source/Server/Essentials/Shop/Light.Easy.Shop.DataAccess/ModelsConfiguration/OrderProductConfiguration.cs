namespace Light.Easy.Booking.DataAccess.ModelsConfiguration
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using Light.Easy.Shop.Domain;
    using Light.Easy.Shop.DataAccess;

    public class OrderProductConfiguration : IEntityTypeConfiguration<OrderProduct>
    {
        public void Configure(EntityTypeBuilder<OrderProduct> builder)
        {
            builder.ToTable(nameof(OrderProduct), ShopDbContext.DefaultSchema).HasKey(x => x.Id);
        }
    }
}

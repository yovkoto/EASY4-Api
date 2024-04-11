namespace Light.Easy.Booking.DataAccess.ModelsConfiguration
{
    using Light.Easy.Shop.DataAccess;
    using Light.Easy.Shop.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class OrderProductConfiguration : IEntityTypeConfiguration<OrderProduct>
    {
        public void Configure(EntityTypeBuilder<OrderProduct> builder)
        {
            builder.ToTable(nameof(OrderProduct), ShopDbContext.DefaultSchema).HasKey(x => x.Id);
        }
    }
}

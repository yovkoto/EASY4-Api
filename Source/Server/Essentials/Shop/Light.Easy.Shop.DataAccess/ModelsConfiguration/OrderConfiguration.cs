namespace Light.Easy.Booking.DataAccess.ModelsConfiguration
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using Light.Easy.Shop.Domain;
    using Light.Easy.Shop.DataAccess;

    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable(nameof(Order), ShopDbContext.DefaultSchema).HasKey(x => x.Id);

            builder.HasOne(x => x.StatusType)
                .WithMany(x => x.Orders)
                .HasForeignKey(x => x.StatusId);
        }
    }
}

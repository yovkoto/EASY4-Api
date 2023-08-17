namespace Light.Easy.Booking.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data.Base;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using static Light.Easy.Shop.Domain.Types;

    public class OrderStatusTypeConfiguration : IEntityTypeConfiguration<OrderStatusType>
    {
        public void Configure(EntityTypeBuilder<OrderStatusType> builder)
        {
            builder.ToTable(nameof(OrderStatusType), EntityShemas.TypeSchema).HasKey(x => x.Id);
        }
    }
}

namespace Light.Easy.Booking.DataAccess.ModelsConfiguration
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using Light.Easy.Shop.Domain;
    using Light.Easy.Shop.DataAccess;
    using static Light.Easy.Shop.Domain.Types;
    using Light.Easy.Domain.Data.Base;

    public class OrderStatusTypeConfiguration : IEntityTypeConfiguration<OrderStatusType>
    {
        public void Configure(EntityTypeBuilder<OrderStatusType> builder)
        {
            builder.ToTable(nameof(OrderStatusType), EntityShemas.TypeSchema).HasKey(x => x.Id);
        }
    }
}

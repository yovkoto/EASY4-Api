namespace Light.Easy.Booking.DataAccess.ModelsConfiguration
{
    using Light.Easy.Booking.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;

    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Order", EntityBase.DefaultSchema);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();

            builder.HasOne(x => x.Contract)
                   .WithOne(x => x.Order)
                   .HasForeignKey<Contract>(x => x.OrderId);

            builder.HasMany(x => x.Documents);

            builder.HasMany(x => x.Steps);

            builder.HasMany(x => x.Products);

            builder.Ignore(x => x.ActivationType);
        }
    }
}

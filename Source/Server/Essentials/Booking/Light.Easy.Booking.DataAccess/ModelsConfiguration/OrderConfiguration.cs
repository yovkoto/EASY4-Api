namespace Light.Easy.Booking.DataAccess.ModelsConfiguration
{
    using Light.Easy.Booking.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable(nameof(Order), BookingDbContext.DefaultSchema);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();

            builder.HasOne(x => x.Contract)
                   .WithOne(x => x.Order)
                   .HasForeignKey<Contract>(x => x.OrderId);

            builder.HasOne(x => x.MnpCustomer)
                   .WithOne()
                   .HasForeignKey<Order>(x => x.MnpCustomerId);

            builder.HasOne(x => x.AccessOwner)
                   .WithOne()
                   .HasForeignKey<Order>(x => x.AccessOwnerId);

            builder.HasMany(x => x.Documents);

            builder.HasMany(x => x.Steps);

            builder.HasMany(x => x.Products);

            builder.Ignore(x => x.ActivationType);

            builder.Ignore(x => x.BusinessCase);
        }
    }
}

namespace Light.Easy.Booking.DataAccess.ModelsConfiguration
{
    using Light.Easy.Booking.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class OptionConfiguration : IEntityTypeConfiguration<Option>
    {
        public void Configure(EntityTypeBuilder<Option> builder)
        {
            builder.ToTable(nameof(Option), BookingDbContext.DefaultSchema).HasKey(x => x.Id);

            builder.Property(x => x.Id)
                    .ValueGeneratedOnAdd();

            builder.HasOne(x => x.Product)
                   .WithMany(x => x.Options)
                   .HasForeignKey(x => x.ProductId);

            builder.HasOne(x => x.BookedProduct)
                   .WithMany(x => x.Options)
                   .HasForeignKey(x => x.BookedProductId);

            builder.HasOne(x => x.BookableProduct)
                   .WithMany(x => x.Options)
                   .HasForeignKey(x => x.BookableProductId);
        }
    }
}

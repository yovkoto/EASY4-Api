namespace Light.Easy.Booking.DataAccess.ModelsConfiguration
{
    using Light.Easy.Booking.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class BookedProductConfiguration : IEntityTypeConfiguration<BookedProduct>
    {
        public void Configure(EntityTypeBuilder<BookedProduct> builder)
        {
            builder.ToTable(nameof(BookedProduct), EntityBase.DefaultSchema);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();
        }
    }
}

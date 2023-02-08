namespace Light.Easy.Booking.DataAccess.ModelsConfiguration
{
    using Light.Easy.Booking.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class BookableProductConfiguration : IEntityTypeConfiguration<BookableProduct>
    {
        public void Configure(EntityTypeBuilder<BookableProduct> builder)
        {
            builder.ToTable(nameof(BookableProduct), BookingDbContext.DefaultSchema);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();

            builder.Ignore(x => x.BusinessCases);
        }
    }
}

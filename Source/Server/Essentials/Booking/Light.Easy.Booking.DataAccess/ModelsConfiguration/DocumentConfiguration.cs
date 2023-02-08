namespace Light.Easy.Booking.DataAccess.ModelsConfiguration
{
    using Light.Easy.Booking.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class DocumentConfiguration : IEntityTypeConfiguration<Document>
    {
        public void Configure(EntityTypeBuilder<Document> builder)
        {
            builder.ToTable(nameof(Document), BookingDbContext.DefaultSchema);
            builder.HasKey(x => new { x.Id });

            builder.Property(x => x.Id).ValueGeneratedOnAdd();

            builder.Ignore(x => x.DocumentType);
        }
    }
}

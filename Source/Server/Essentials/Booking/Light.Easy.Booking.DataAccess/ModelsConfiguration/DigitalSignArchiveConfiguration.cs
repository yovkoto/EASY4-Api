namespace Light.Easy.Booking.DataAccess.ModelsConfiguration
{
    using Light.Easy.Booking.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class DigitalSignArchiveConfiguration : IEntityTypeConfiguration<DigitalSignArchive>
    {
        public void Configure(EntityTypeBuilder<DigitalSignArchive> builder)
        {
            builder.ToTable(nameof(DigitalSignArchive), BookingDbContext.DefaultSchema);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();
        }
    }
}

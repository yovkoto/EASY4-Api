namespace Light.Easy.Booking.DataAccess.ModelsConfiguration
{
    using Light.Easy.Booking.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class PortationTypeConfiguration : IEntityTypeConfiguration<PortationType>
    {
        public void Configure(EntityTypeBuilder<PortationType> builder)
        {
            builder.ToTable(nameof(PortationType), EntityBase.TypeSchema);
            builder.HasKey(x => new { x.Id });

            builder.Property(x => x.Id).ValueGeneratedOnAdd();
        }
    }
}

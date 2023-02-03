namespace Light.Easy.Booking.DataAccess.ModelsConfiguration
{
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.Data.Base;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class ActivationTypeConfiguration : IEntityTypeConfiguration<ActivationType>
    {
        public void Configure(EntityTypeBuilder<ActivationType> builder)
        {
            builder.ToTable(nameof(ActivationType), EntityShemas.TypeSchema);
            builder.HasKey(x => new { x.Id });

            builder.Property(x => x.Id).ValueGeneratedOnAdd();
        }
    }
}

namespace Light.Easy.Booking.DataAccess.ModelsConfiguration
{
    using Light.Easy.Booking.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class ActivationTypeConfiguration : IEntityTypeConfiguration<ActivationType>
    {
        public void Configure(EntityTypeBuilder<ActivationType> builder)
        {
            builder.ToTable(nameof(ActivationType), EntityBase.TypeSchema);
            builder.HasKey(x => new { x.Id });

            builder.Property(x => x.Id).ValueGeneratedOnAdd();
        }
    }
}

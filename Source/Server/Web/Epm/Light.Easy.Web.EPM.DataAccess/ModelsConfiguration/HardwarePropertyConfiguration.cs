namespace Light.Easy.Web.EPM.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class HardwarePropertyConfiguration : IEntityTypeConfiguration<HardwareProperty>
    {
        public void Configure(EntityTypeBuilder<HardwareProperty> builder)
        {
            builder.ToTable(nameof(HardwareProperty), Brand.Schema);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();

            builder.HasOne(x => x.Hardware)
                   .WithMany(x => x.Properties)
                   .HasForeignKey(x => x.HardwareId);

            builder.HasOne(x => x.Hardware);

            builder.HasOne(x => x.Property);
        }
    }
}

namespace Light.Easy.Web.EPM.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class OptionMapConfiguration : IEntityTypeConfiguration<OptionMap>
    {
        public void Configure(EntityTypeBuilder<OptionMap> builder)
        {
            builder.ToTable(nameof(OptionMap), Brand.Schema);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();

            builder.Property(x => x.Mandatory)
                   .IsRequired(false);

            builder.Property(x => x.Available)
                   .IsRequired(false);

            builder.HasOne(x => x.Option);

            builder.HasOne(x => x.ProductHardware)
                   .WithMany(x => x.OptionMaps)
                   .HasForeignKey(x => x.ProductHardwareId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Ignore(x => x.BusinessCase);

            builder.Ignore(x => x.ActivationType);
        }
    }
}

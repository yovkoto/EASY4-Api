namespace Light.Easy.Web.EPM.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class ProductHardwareConfiguration : IEntityTypeConfiguration<ProductHardware>
    {
        public void Configure(EntityTypeBuilder<ProductHardware> builder)
        {
            builder.ToTable(nameof(ProductHardware), Brand.Schema).HasKey(x => x.Id);

            builder.Property(x => x.Id).ValueGeneratedOnAdd();

            builder.HasOne(x => x.Hardware).WithMany().HasForeignKey(x => x.HardwareId).IsRequired(false);
            builder.HasOne(x => x.Product).WithMany(x => x.ProductHardware).HasForeignKey(x => x.ProductId);

            builder.HasMany(x => x.OptionMaps)
                   .WithOne(x => x.ProductHardware)
                   .HasForeignKey(x => x.ProductHardwareId);

            builder.Ignore(x => x.BusinessCase);

            builder.Ignore(x => x.ActivationType);

            builder.Property(x => x.UltraCard)
                  .IsRequired(false);
        }

    }
}

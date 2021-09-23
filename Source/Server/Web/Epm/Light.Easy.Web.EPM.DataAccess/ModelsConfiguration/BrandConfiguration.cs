namespace Light.Easy.Web.EPM.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class BrandConfiguration : IEntityTypeConfiguration<Brand>
    {
        public void Configure(EntityTypeBuilder<Brand> builder)
        {
            builder.ToTable(nameof(Brand), Brand.Schema);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();

            builder.HasMany(x => x.Products)
                   .WithOne(x => x.Brand)
                   .HasForeignKey(x => x.BrandId);

            builder.HasMany(x => x.Options)
                   .WithOne(x => x.Brand)
                   .HasForeignKey(x => x.BrandId);

            builder.HasMany(x => x.Hardware)
                   .WithOne(x => x.Brand)
                   .HasForeignKey(x => x.BrandId);

            builder.Ignore(x => x.Maps);

            builder.Ignore(x => x.ProductHardware);

            builder.Ignore(x => x.Excludes);
        }
    }
}

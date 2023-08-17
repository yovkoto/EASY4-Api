namespace Light.Easy.Web.EPM.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class ProductFamilyConfiguration : IEntityTypeConfiguration<ProductFamily>
    {
        public void Configure(EntityTypeBuilder<ProductFamily> builder)
        {
            builder.ToTable(nameof(ProductFamily), Brand.Schema);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();

            builder.Property(x => x.Sort)
                   .IsRequired(false);
        }
    }
}

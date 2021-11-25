namespace Light.Easy.Web.EPM.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable(nameof(Product), Brand.Schema);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();

            builder.Property(x => x.ActiveStatus).HasDefaultValue(Domain.Data.Base.EEntityActiveStatus.Active);

            builder.HasOne(x => x.Family)
                .WithMany(x => x.Products)
                .HasForeignKey(x => x.FamilyId);

            builder.HasMany(x => x.ProductHardware)
                   .WithOne(x => x.Product)
                   .HasForeignKey(x => x.ProductId);

            builder.HasMany(x => x.Properties)
                   .WithOne(x => x.Product)
                   .HasForeignKey(x => x.ProductId);

            builder.HasOne(x => x.Brand)
                   .WithMany(x => x.Products)
                   .HasForeignKey(x => x.BrandId);

            builder.HasOne(x => x.Family)
                   .WithMany(x => x.Products)
                   .HasForeignKey(x => x.FamilyId);

            //builder.Ignore(x => x.CreditDebitType);

            builder.Ignore(x => x.CreditDebit);
        }
    }
}

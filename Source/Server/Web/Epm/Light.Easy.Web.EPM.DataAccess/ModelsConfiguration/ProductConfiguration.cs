namespace Light.Easy.Web.EPM.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.Base;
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

            builder.Property(x => x.ActiveStatus).HasDefaultValue(EEntityActiveStatus.Active);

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

            builder.HasOne(x => x.Category)
                   .WithMany(x => x.Products)
                   .HasForeignKey(x => x.CategoryId);

            builder.Ignore(x => x.CreditDebit);
            builder.Ignore(x => x.CustomerType);

            builder.Property(x => x.ActivationFee)
                 .IsRequired(false);

            builder.Property(x => x.AgeValidation).HasColumnType("varchar(31)");

            builder.Property(x => x.Key).HasColumnType("varchar(63)");
            builder.HasIndex(x => x.Key).IsUnique(true).HasDatabaseName("uidx_product_key");

            builder.Property(x => x.MonthlyFee)
                 .IsRequired(false);

            builder.Property(x => x.AgeValidation)
            .HasColumnType("varchar(40)")
                .IsRequired(false);
        }
    }
}

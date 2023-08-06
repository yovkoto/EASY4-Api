namespace Light.Easy.Web.EPM.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.Base;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class OptionConfiguration : IEntityTypeConfiguration<Option>
    {
        public void Configure(EntityTypeBuilder<Option> builder)
        {
            builder.ToTable(nameof(Option), Brand.Schema);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();

            builder.HasOne(x => x.Family)
                .WithMany(x => x.Options)
                .HasForeignKey(x => x.FamilyId);

            builder.Property(x => x.ActiveStatus).HasDefaultValue(EEntityActiveStatus.Active);

            builder.Property(x => x.AgeValidation).HasColumnType("varchar(31)");

            builder.Property(x => x.Key).HasColumnType("varchar(63)");
            builder.HasIndex(x => x.Key).IsUnique(true).HasDatabaseName("uidx_option_key");

            builder.HasOne(x => x.Brand)
                   .WithMany(x => x.Options)
                   .HasForeignKey(x => x.BrandId);

            builder.HasMany(x => x.ExcludesOptions);

            // builder.HasMany(x => x.OptionOptionGroups);

            builder.Ignore(x => x.Excludes);
        }
    }
}

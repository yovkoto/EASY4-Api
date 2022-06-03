namespace Light.Easy.Web.EPM.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class OptionPropertyConfiguration : IEntityTypeConfiguration<OptionProperty>
    {
        public void Configure(EntityTypeBuilder<OptionProperty> builder)
        {
            builder.ToTable(nameof(OptionProperty), Brand.Schema);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();

            builder.HasOne(x => x.Option)
                   .WithMany(x => x.Properties)
                   .HasForeignKey(x => x.OptionId);

            builder.HasOne(x => x.Option);

            builder.HasOne(x => x.Property);

        }
    }
}

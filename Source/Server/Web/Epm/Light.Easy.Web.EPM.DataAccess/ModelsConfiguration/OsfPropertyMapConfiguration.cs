namespace Light.Easy.Web.EPM.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class OsfPropertyMapConfiguration : IEntityTypeConfiguration<OsfPropertyMap>
    {
        public void Configure(EntityTypeBuilder<OsfPropertyMap> builder)
        {
            builder.ToTable(nameof(OsfPropertyMap), Brand.Schema);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();

            builder.Ignore(x => x.SourceTypeId);

            builder.Ignore(x => x.TargetTypeId);

            builder.Ignore(x => x.TargetType);

            builder.Ignore(x => x.SourceType);

            builder.Ignore(x => x.ContractSummaryType);

            builder.Ignore(x => x.Prices);
        }
    }
}

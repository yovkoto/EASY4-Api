namespace Light.Easy.Web.Am.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Web.Am.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using Light.Easy.Domain.Data.Base;

    public class AccountRegionTypeConfiguration : IEntityTypeConfiguration<AccountRegionType>
    {
        public void Configure(EntityTypeBuilder<AccountRegionType> builder)
        {
            builder.ToTable(nameof(AccountRegionType), EntityShemas.TypeSchema);

            builder.HasKey(x => x.Id);
        }
    }
}
namespace Light.Easy.Web.AM.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Web.Am.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class AccountFilterTypeConfiguration : IEntityTypeConfiguration<AccountFilterType>
    {
        public void Configure(EntityTypeBuilder<AccountFilterType> builder)
        {
            builder.ToTable(nameof(AccountFilterType), EntityShemas.TypeSchema)
                .HasKey(x => x.Id);
        }
    }
}

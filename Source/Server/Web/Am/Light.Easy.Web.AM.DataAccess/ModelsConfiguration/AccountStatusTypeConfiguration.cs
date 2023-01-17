namespace Light.Easy.Web.Am.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Web.Am.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using Light.Easy.Domain.Data.Base;

    public class AccountStatusTypeConfiguration : IEntityTypeConfiguration<AccountStatusType>
    {
        public void Configure(EntityTypeBuilder<AccountStatusType> builder)
        {
            builder.ToTable(nameof(AccountStatusType), EntityShemas.TypeSchema);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id).HasMaxLength(2);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();
        }
    }
}

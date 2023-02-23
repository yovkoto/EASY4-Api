namespace Light.Easy.Web.Am.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class AccountPropertiesConfiguration : IEntityTypeConfiguration<AccountProperties>
    {
        public void Configure(EntityTypeBuilder<AccountProperties> builder)
        {
            builder.ToTable(nameof(AccountProperties), AmDbContext.DefaultSchema).HasKey(x => x.Id);

            builder.HasOne(x => x.Account)
                .WithOne(x => x.Properties)
                .HasPrincipalKey<Account>(x => x.Void)
                .HasForeignKey<AccountProperties>(x => x.Id);
        }
    }
}

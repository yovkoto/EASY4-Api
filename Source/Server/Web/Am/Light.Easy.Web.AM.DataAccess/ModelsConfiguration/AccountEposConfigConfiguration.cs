namespace Light.Easy.Web.Am.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class AccountEposConfigConfiguration : IEntityTypeConfiguration<AccountEposConfig>
    {
        public void Configure(EntityTypeBuilder<AccountEposConfig> builder)
        {
            builder.ToTable(nameof(AccountEposConfig), AmDbContext.DefaultSchema)
                .HasKey(x => x.Id);

            builder.Property(x => x.Cc).HasMaxLength(5);

            builder.Property(x => x.Ndc).HasMaxLength(10);

            builder.Property(x => x.Sn).HasMaxLength(20);

            builder.HasOne(x => x.Account)
                .WithOne(x => x.EposConfig)
                .HasPrincipalKey<Account>(x => x.Void)
                .HasForeignKey<AccountEposConfig>(x => x.Id);
        }
    }
}

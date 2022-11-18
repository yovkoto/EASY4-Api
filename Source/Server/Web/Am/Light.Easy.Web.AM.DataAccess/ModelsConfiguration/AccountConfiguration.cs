namespace Light.Easy.Web.Am.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Web.Am.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.ToTable(nameof(Account), AmDbContext.DefaultSchema).HasKey(x => x.Id);

            builder.Property(x => x.Void).HasMaxLength(16);

            builder.Property(x => x.Vpkn).HasMaxLength(16);

            builder.Property(x => x.RmsId).HasMaxLength(16);

            builder.Property(x => x.Fnvoid).HasMaxLength(16);

            builder.Property(x => x.Name).HasMaxLength(128);

            builder.HasOne(x => x.Region)
                .WithMany(x => x.Accounts)
                .HasForeignKey(x => x.RegionId);
        }
    }
}

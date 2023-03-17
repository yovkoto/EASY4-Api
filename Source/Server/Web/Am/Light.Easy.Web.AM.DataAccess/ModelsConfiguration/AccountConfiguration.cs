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

            builder.Property(x => x.StatusCode).HasMaxLength(2);

            builder.Property(x => x.ParentId).HasMaxLength(16);

            builder.Property(x => x.SfForm).HasMaxLength(2);

            builder.Property(x => x.SfType).HasMaxLength(2);

            builder.HasOne(x => x.AccountType)
                .WithMany(x => x.Accounts)
                .HasForeignKey(x => x.AccountTypeId);

            builder.HasOne(x => x.RegionType)
                .WithMany(x => x.Accounts)
                .HasForeignKey(x => x.RegionId);

            builder.HasOne(x => x.StatusType)
                .WithMany(x => x.Accounts)
                .HasForeignKey(x => x.StatusCode);
        }
    }
}

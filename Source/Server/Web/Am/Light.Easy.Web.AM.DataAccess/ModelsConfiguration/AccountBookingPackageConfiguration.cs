namespace Light.Easy.Web.Am.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Web.Am.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class AccountBookingPackageConfiguration : IEntityTypeConfiguration<AccountBookingPackage>
    {
        public void Configure(EntityTypeBuilder<AccountBookingPackage> builder)
        {
            builder.ToTable(nameof(AccountBookingPackage), AmDbContext.DefaultSchema).HasKey(x => new { x.Type, x.Form, x.PackageId });

            builder.Property(x => x.Type).HasMaxLength(2);

            builder.Property(x => x.Form).HasMaxLength(2);
        }
    }
}

namespace Light.Easy.Web.Am.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Web.Am.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using Light.Easy.Domain.Data.Base;

    public class AccountBookingPackageTypeConfiguration : IEntityTypeConfiguration<AccountBookingPackageType>
    {
        public void Configure(EntityTypeBuilder<AccountBookingPackageType> builder)
        {
            builder.ToTable(nameof(AccountBookingPackageType), EntityShemas.TypeSchema);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();
        }
    }
}

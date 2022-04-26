namespace Light.Easy.Web.EPM.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.Base;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class HardwareConfiguration : IEntityTypeConfiguration<Hardware>
    {
        public void Configure(EntityTypeBuilder<Hardware> builder)
        {
            builder.ToTable(nameof(Hardware), Brand.Schema);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();

            builder.Property(x => x.ActiveStatus).HasDefaultValue(EEntityActiveStatus.Active);

            builder.HasOne(x => x.Brand)
                   .WithMany(x => x.Hardware)
                   .HasForeignKey(x => x.BrandId);

            builder.Property(x => x.Key).HasColumnType("varchar(63)");
            builder.HasIndex(x => x.Key).IsUnique(true).HasDatabaseName("uidx_hardware_key");

            builder.Property(x => x.ActivationFee)
                   .IsRequired(false);

            builder.Property(x => x.MonthlyFee)
                  .IsRequired(false);
        }

    }
}

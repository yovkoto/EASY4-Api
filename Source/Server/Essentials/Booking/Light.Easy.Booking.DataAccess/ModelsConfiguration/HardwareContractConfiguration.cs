namespace Light.Easy.Booking.DataAccess.ModelsConfiguration
{
    using Light.Easy.Booking.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class HardwareContractConfiguration : IEntityTypeConfiguration<HardwareContract>
    {
        public void Configure(EntityTypeBuilder<HardwareContract> builder)
        {
            builder.ToTable(nameof(HardwareContract), BookingDbContext.DefaultSchema);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();

            builder.HasOne(x => x.Product)
                   .WithMany(x => x.HardwareContracts)
                   .HasForeignKey(x => x.ProductId);
        }
    }
}

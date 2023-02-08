namespace Light.Easy.Booking.DataAccess.ModelsConfiguration
{
    using Light.Easy.Booking.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class ContractCancellationConfiguration : IEntityTypeConfiguration<ContractCancellation>
    {
        public void Configure(EntityTypeBuilder<ContractCancellation> builder)
        {
            builder.ToTable(nameof(ContractCancellation), BookingDbContext.DefaultSchema).HasKey(x => x.Id);

            builder.Property(x => x.Id).ValueGeneratedOnAdd();

            builder.HasOne(x => x.Contract)
                   .WithOne(x => x.ContractCancellation)
                   .HasForeignKey<Contract>(x => x.ContractId);
        }
    }
}

namespace Light.Easy.Booking.DataAccess.ModelsConfiguration
{
    using Light.Easy.Booking.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class ContractConfiguration : IEntityTypeConfiguration<Contract>
    {
        public void Configure(EntityTypeBuilder<Contract> builder)
        {
            builder.ToTable(nameof(Contract), BookingDbContext.DefaultSchema).HasKey(x => x.Id);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();

            builder.HasOne(x => x.Customer)
               .WithMany(x => x.Contracts)
               .HasForeignKey(x => x.CustomerId);

            builder.HasOne(x => x.BookedProduct)
                   .WithOne(x => x.Contract)
                   .HasForeignKey<BookedProduct>(x => x.ContractId);

            builder.HasMany(x => x.BookableProducts)
                   .WithOne(x => x.Contract)
                   .HasForeignKey(x => x.ContractId);

            builder.HasOne(x => x.ContractCancellation)
                   .WithOne(x => x.Contract)
                   .HasForeignKey<ContractCancellation>(x => x.ContractId);

            builder.Ignore(x => x.Model);
        }
    }
}

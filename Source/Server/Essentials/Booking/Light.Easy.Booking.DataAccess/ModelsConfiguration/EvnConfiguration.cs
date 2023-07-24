namespace Light.Easy.Booking.DataAccess.ModelsConfiguration
{
    using Light.Easy.Booking.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class EvnConfiguration : IEntityTypeConfiguration<Evn>
    {
        public void Configure(EntityTypeBuilder<Evn> builder)
        {
            builder.ToTable(nameof(Evn), BookingDbContext.DefaultSchema);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();

            builder.HasOne(x => x.Customer)
                   .WithOne(x => x.Evn)
                   .HasForeignKey<Evn>(x => x.CustomerId);

            builder.Ignore(x => x.EvnType);
            builder.Ignore(x => x.BillingType);
        }
    }
}

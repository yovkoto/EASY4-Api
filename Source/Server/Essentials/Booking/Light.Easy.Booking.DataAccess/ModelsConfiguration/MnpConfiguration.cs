namespace Light.Easy.Booking.DataAccess.ModelsConfiguration
{
    using Light.Easy.Booking.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    //public class MnpConfiguration : IEntityTypeConfiguration<Mnp>
    //{
    //    public void Configure(EntityTypeBuilder<Mnp> builder)
    //    {
    //        builder.ToTable(nameof(Mnp), BookingDbContext.DefaultSchema);

    //        builder.Property(x => x.Id)
    //               .ValueGeneratedOnAdd();

    //        builder.HasOne(x => x.Order)
    //               .WithOne(x => x.Mnp)
    //               .HasForeignKey<Mnp>(x => x.OrderId);

    //        builder.Ignore(x => x.Type);
    //    }
    //}
}

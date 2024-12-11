namespace Light.Easy.Booking.DataAccess.ModelsConfiguration
{
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.Data.Base;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class DigitalSignSkipReasonConfiguration : IEntityTypeConfiguration<DigitalSignSkipReason>
    {
        public void Configure(EntityTypeBuilder<DigitalSignSkipReason> builder)
        {
            builder.ToTable(nameof(DigitalSignSkipReason), BookingDbContext.DefaultSchema);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();
        }
    }
}

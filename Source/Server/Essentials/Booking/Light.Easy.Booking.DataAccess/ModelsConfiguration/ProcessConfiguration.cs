namespace Light.Easy.Booking.DataAccess.ModelsConfiguration
{
    using Microsoft.EntityFrameworkCore;
    using Light.Easy.Booking.Domain;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using Process = Domain.Process;

    public class ProcessConfiguration : IEntityTypeConfiguration<Process>
    {
        public void Configure(EntityTypeBuilder<Process> builder)
        {
            builder.ToTable(nameof(Process), BookingDbContext.DefaultSchema);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();

            builder.HasMany(x => x.Orders);
        }
    }
}

namespace Light.Easy.Web.Am.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Web.Am.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class VAccountBookingConfiguration : IEntityTypeConfiguration<VAccountBooking>
    {
        public void Configure(EntityTypeBuilder<VAccountBooking> builder)
        {
            builder.ToTable(nameof(VAccountBooking), AmDbContext.DefaultSchema).HasKey(x => new { x.VodafoneId });
        }
    }
}

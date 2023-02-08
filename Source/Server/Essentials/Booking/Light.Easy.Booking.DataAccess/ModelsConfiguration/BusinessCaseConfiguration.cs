namespace Light.Easy.Booking.DataAccess.ModelsConfiguration
{
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.Data.Base;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class BusinessCaseConfiguration : IEntityTypeConfiguration<BusinessCase>
    {
        public void Configure(EntityTypeBuilder<BusinessCase> builder)
        {
            builder.ToTable(nameof(BusinessCase), EntityShemas.TypeSchema);
            builder.HasKey(x => new { x.Id });

            builder.Property(x => x.Id).ValueGeneratedOnAdd();
        }
    }
}

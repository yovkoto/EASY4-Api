namespace Light.Easy.Web.Log.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Web.Log.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class MonitoringTypesConfiguration : IEntityTypeConfiguration<MonitoringType>
    {
        public void Configure(EntityTypeBuilder<MonitoringType> builder)
        {
            builder.ToTable(nameof(MonitoringType), EntityShemas.TypeSchema);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.HasData(
                new MonitoringStatusType { Id = (int)EMonitoringType.Info, Name = EMonitoringType.Info.ToString() },
                new MonitoringStatusType { Id = (int)EMonitoringType.Status, Name = EMonitoringType.Status.ToString() },
                new MonitoringStatusType { Id = (int)EMonitoringType.Login, Name = EMonitoringType.Login.ToString() },
                new MonitoringStatusType { Id = (int)EMonitoringType.Booking, Name = EMonitoringType.Booking.ToString() }
            );
        }
    }
}

namespace Light.Easy.Web.Log.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Web.Log.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class MonitoringStatusTypesConfiguration : IEntityTypeConfiguration<MonitoringStatusType>
    {
        public void Configure(EntityTypeBuilder<MonitoringStatusType> builder)
        {
            builder.ToTable(nameof(MonitoringStatusType), EntityShemas.TypeSchema);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            builder.HasData(
                new MonitoringStatusType { Id = (int)EMonitoringStatus.Ok, Name = EMonitoringStatus.Ok.ToString() },
                new MonitoringStatusType { Id = (int)EMonitoringStatus.Warning, Name = EMonitoringStatus.Warning.ToString() },
                new MonitoringStatusType { Id = (int)EMonitoringStatus.Error, Name = EMonitoringStatus.Error.ToString() },
                new MonitoringStatusType { Id = (int)EMonitoringStatus.Info, Name = EMonitoringStatus.Info.ToString() },
                new MonitoringStatusType { Id = (int)EMonitoringStatus.Json, Name = EMonitoringStatus.Json.ToString() }
            );
        }
    }
}

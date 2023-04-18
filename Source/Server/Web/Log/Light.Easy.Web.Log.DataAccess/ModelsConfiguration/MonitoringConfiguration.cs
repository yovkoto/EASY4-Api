namespace Light.Easy.Web.Log.DataAccess.ModelsConfiguration
{
    using Light.Easy.Web.Log.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class MonitoringConfiguration : IEntityTypeConfiguration<MonitoringEntity>
    {
        public void Configure(EntityTypeBuilder<MonitoringEntity> builder)
        {
            builder.ToTable("Monitoring", MonitoringEntity.DefaultSchema).HasKey(x => x.Id);
        }
    }
}

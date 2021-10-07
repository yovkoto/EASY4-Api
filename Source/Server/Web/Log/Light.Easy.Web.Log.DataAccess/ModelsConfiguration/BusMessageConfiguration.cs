namespace Light.Easy.Web.Log.DataAccess.ModelsConfiguration
{
    using Light.Easy.Web.Log.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class BusMessageConfiguration : IEntityTypeConfiguration<BusMessageEntity>
    {
        public void Configure(EntityTypeBuilder<BusMessageEntity> builder)
        {
            builder.ToTable("BusMessages", LogEntityBase.DefaultSchema);
            builder.Property(x => x.Id).HasColumnType("varchar(260)");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Message).HasColumnType("varchar(max)");
            builder.Property(x => x.QueueName).HasColumnType("varchar(260)"); // https://docs.microsoft.com/en-us/azure/service-bus-messaging/service-bus-azure-and-service-bus-queues-compared-contrasted -> Service Bus queue names can be up to 260 characters long 
        }
    }
}

namespace Light.Easy.Web.Log.DataAccess.ModelsConfiguration
{
    using Light.Easy.Web.Log.Domain;
    using Light.Easy.Web.Log.Domain.Models;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class SentEmailNotificationsConfiguration : IEntityTypeConfiguration<SentEmailNotificationEntity>
    {
        public void Configure(EntityTypeBuilder<SentEmailNotificationEntity> builder)
        {
            builder.ToTable("SentNotificationEmails", LogEntityBase.DefaultSchema);

            builder.HasKey(x => x.Id);
        }
    }
}

namespace Light.Easy.Web.Log.DataAccess.ModelsConfiguration
{
    using Light.Easy.Web.Log.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class SendMessageLogEntityConfiguration : IEntityTypeConfiguration<SendMessageLogEntity>
    {
        public void Configure(EntityTypeBuilder<SendMessageLogEntity> builder)
        {
            builder.ToTable("SendMessages", LogEntityBase.DefaultSchema);

            builder.HasKey(x => x.Id);
            builder.Property(f => f.Id).ValueGeneratedOnAdd();

            builder.Property(x => x.Reciever).HasMaxLength(100).IsRequired(true);
            builder.Property(x => x.Sender).HasMaxLength(100);

            builder.Property(x => x.Subject).HasMaxLength(512).IsRequired(true);

            builder.Property(x => x.Body).HasMaxLength(int.MaxValue);
        }
    }
}

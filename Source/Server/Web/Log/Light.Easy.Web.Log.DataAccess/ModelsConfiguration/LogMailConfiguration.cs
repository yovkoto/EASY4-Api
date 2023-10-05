namespace Light.Easy.Web.Log.DataAccess.ModelsConfiguration
{
    using Light.Easy.Web.Log.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class LogMailConfiguration : IEntityTypeConfiguration<LogMail>
    {
        public void Configure(EntityTypeBuilder<LogMail> builder)
        {
            builder.ToTable("Mail", LogEntityBase.DefaultSchema);

            builder.HasKey(x => x.Id);
        }
    }
}

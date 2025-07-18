namespace Light.Easy.Web.Log.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Web.Log.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class LogWebRequestConfiguration : IEntityTypeConfiguration<LogWebRequest>
    {
        public void Configure(EntityTypeBuilder<LogWebRequest> builder)
        {
            builder.ToTable("WebRequest", LogEntityBase.DefaultSchema);
            builder.HasKey(x => x.Id);
            builder.Property(x => x.RequestHeaders).HasMaxLength(8000);
            builder.Property(x => x.Container).HasMaxLength(150);
            builder.Ignore(x => x.LogContext);
        }
    }
}

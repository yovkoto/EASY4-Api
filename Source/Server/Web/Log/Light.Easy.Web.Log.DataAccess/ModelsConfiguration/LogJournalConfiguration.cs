namespace Light.Easy.Web.Log.DataAccess.ModelsConfiguration
{
    using Light.Easy.Web.Log.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class LogJournalConfiguration : IEntityTypeConfiguration<LogJournal>
    {
        public void Configure(EntityTypeBuilder<LogJournal> builder)
        {
            builder.ToTable("Journal", LogEntityBase.DefaultSchema);
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Container).HasMaxLength(150);
        }
    }
}

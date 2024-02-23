namespace Light.Easy.Osf.DataAccess.ModelsConfiguration
{
    using Light.Easy.Osf.Domain.VVL;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class ImportTippConfiguration : IEntityTypeConfiguration<ImportTipp>
    {
        public void Configure(EntityTypeBuilder<ImportTipp> builder)
        {
            builder.ToTable(nameof(ImportTipp), OsfDbContext.DefaultSchema)
                .HasKey(x => x.Id);

            builder.Property(x => x.Id).ValueGeneratedOnAdd();
        }
    }
}

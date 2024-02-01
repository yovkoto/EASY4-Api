namespace Light.Easy.Osf.DataAccess.ModelsConfiguration
{
    using Light.Easy.Osf.Domain.VVL;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class ImportVVLConfiguration : IEntityTypeConfiguration<ImportVVL>
    {
        public void Configure(EntityTypeBuilder<ImportVVL> builder)
        {
            builder.ToTable(nameof(ImportVVL), OsfDbContext.DefaultSchema)
                .HasKey(x => x.Id);

            builder.Property(x => x.Id).ValueGeneratedOnAdd();
        }
    }
}

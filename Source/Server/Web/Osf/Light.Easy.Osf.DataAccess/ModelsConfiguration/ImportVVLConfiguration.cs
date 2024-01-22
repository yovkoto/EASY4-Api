namespace Light.Easy.Osf.DataAccess.ModelsConfiguration
{
    using Light.Easy.Osf.Domain.VVL;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class ImportVVLConfiguration : IEntityTypeConfiguration<VVLModel>
    {
        public void Configure(EntityTypeBuilder<VVLModel> builder)
        {
            builder.ToTable(nameof(VVLModel), OsfDbContext.DefaultSchema)
                .HasKey(x => x.Id);

            builder.Property(x => x.Id).ValueGeneratedOnAdd();
        }
    }
}

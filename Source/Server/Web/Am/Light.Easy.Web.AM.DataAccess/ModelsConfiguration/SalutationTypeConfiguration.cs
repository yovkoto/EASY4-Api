namespace Light.Easy.Web.Am.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Web.Am.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class SalutationTypeConfiguration : IEntityTypeConfiguration<SalutationType>
    {
        public void Configure(EntityTypeBuilder<SalutationType> builder)
        {
            builder.ToTable(nameof(SalutationType), EntityShemas.TypeSchema)
                .HasKey(x => x.Id);
        }
    }
}

namespace Light.Easy.Web.Am.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Web.Am.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class ApplicationTypeConfiguration : IEntityTypeConfiguration<ApplicationType>
    {
        public void Configure(EntityTypeBuilder<ApplicationType> builder)
        {
            builder.ToTable(nameof(ApplicationType), EntityShemas.TypeSchema).HasKey(x => x.Id);
        }
    }
}

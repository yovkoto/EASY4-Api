namespace Light.Easy.Web.Am.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Web.Am.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class VodafoneControllerConfiguration : IEntityTypeConfiguration<VodafoneController>
    {
        public void Configure(EntityTypeBuilder<VodafoneController> builder)
        {
            builder.ToTable(nameof(VodafoneController), AmDbContext.DefaultSchema).HasKey(x => x.Id);
        }
    }
}

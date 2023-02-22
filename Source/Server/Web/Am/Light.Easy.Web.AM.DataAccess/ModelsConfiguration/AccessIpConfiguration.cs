namespace Light.Easy.Web.Am.DataAccess.ModelsConfiguration
{
    using Light.Easy.Web.Am.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class AccessIpConfiguration : IEntityTypeConfiguration<AccessIp>
    {
        public void Configure(EntityTypeBuilder<AccessIp> builder)
        {
            builder.ToTable(nameof(AccessIp), AmDbContext.DefaultSchema).HasKey(x => x.Id);
        }
    }
}

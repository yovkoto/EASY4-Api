namespace Light.Easy.Web.AM.DataAccess.ModelsConfiguration
{
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.AM.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class PortalAccessRolesConfiguration : IEntityTypeConfiguration<PortalAccessRoles>
    {
        public void Configure(EntityTypeBuilder<PortalAccessRoles> builder)
        {
            builder.ToTable(nameof(PortalAccessRoles), AmDbContext.DefaultSchema).HasKey(x => x.Id);
        }
    }
}

namespace Light.Easy.Scim.Domain.DataAccess.ModelConfigurations
{
    using Light.Easy.Scim.Domain.DataAccess.DBObjects;
    using Light.Easy.Scim.Domain.DataAccess.Entities;
    using Light.Easy.Web.Scim.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class VersionConfiguration : IEntityTypeConfiguration<ScimDefinitionVersion>
    {
        public void Configure(EntityTypeBuilder<ScimDefinitionVersion> builder)
        {
            builder.ToTable(Tables.Version, ScimDbContext.DefaultSchema)
                           .HasKey(x => x.Id);
        }
    }
}

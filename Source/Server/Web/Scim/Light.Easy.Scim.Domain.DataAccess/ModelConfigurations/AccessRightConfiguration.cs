namespace Light.Easy.Scim.Domain.DataAccess.ModelConfigurations
{
    using Light.Easy.Scim.Domain.DataAccess.DBObjects;
    using Light.Easy.Scim.Domain.DataAccess.Entities;
    using Light.Easy.Web.Scim.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class AccessRightConfiguration : IEntityTypeConfiguration<AccessRight>
    {
        public void Configure(EntityTypeBuilder<AccessRight> builder)
        {
            builder.ToTable(Tables.AccessRight, ScimDbContext.DefaultSchema)
                           .HasKey(x => x.Id);
        }
    }
}

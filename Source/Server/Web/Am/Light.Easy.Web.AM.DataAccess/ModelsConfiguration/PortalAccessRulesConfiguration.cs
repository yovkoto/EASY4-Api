namespace Light.Easy.Web.AM.DataAccess.ModelsConfiguration
{
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.AM.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class PortalAccessRulesConfiguration : IEntityTypeConfiguration<PortalAccessRules>
    {
        public void Configure(EntityTypeBuilder<PortalAccessRules> builder)
        {
            builder.ToTable(nameof(PortalAccessRules), AmDbContext.DefaultSchema).HasKey(x => x.Id);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();
        }
    }
}

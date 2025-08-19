namespace Light.Easy.Scim.Domain.DataAccess.ModelConfigurations
{
    using Light.Easy.Scim.Domain.DataAccess.Entities;
    using Light.Easy.Web.Scim.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class ScimAccountConfiguration : IEntityTypeConfiguration<ScimAccount>
    {
        public void Configure(EntityTypeBuilder<ScimAccount> builder)
        {
            builder.ToTable(nameof(ScimDbContext.Account), ScimDbContext.DefaultSchema).HasKey(x => x.Id);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();

            builder.
                HasMany(x => x.Memberships)
                .WithOne(x => x.Account);

            builder.
                HasMany(x => x.Properties)
                .WithOne(x => x.Account);

            builder.
                HasMany(x => x.TEST)
                .WithOne(x => x.Account);
        }
    }
}

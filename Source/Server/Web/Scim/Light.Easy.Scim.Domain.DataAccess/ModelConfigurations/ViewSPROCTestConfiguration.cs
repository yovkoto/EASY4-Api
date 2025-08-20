namespace Light.Easy.Scim.Domain.DataAccess.ModelConfigurations
{
    using Light.Easy.Scim.Domain.DataAccess.Entities;
    using Light.Easy.Web.Scim.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class ViewSPROCTestConfiguration : IEntityTypeConfiguration<ViewSPROCTest>
    {
        public void Configure(EntityTypeBuilder<ViewSPROCTest> builder)
        {
            builder.ToView(DBObjects.Views.AccountProperties, ScimDbContext.DefaultSchema).HasKey(x => x.Id);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();

            builder
                    .HasOne(x => x.Account);

            //builder
            //        .HasOne(x => x.Property);

            builder
                    .HasOne(x => x.Version);
        }
    }
}

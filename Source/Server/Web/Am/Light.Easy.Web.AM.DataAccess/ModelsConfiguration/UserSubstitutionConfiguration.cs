namespace Light.Easy.Web.Am.DataAccess.ModelsConfiguration
{
    using Light.Easy.Web.Am.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class UserSubstitutionConfiguration : IEntityTypeConfiguration<UserSubstitution>
    {
        public void Configure(EntityTypeBuilder<UserSubstitution> builder)
        {
            builder.ToTable(nameof(UserSubstitution), AmDbContext.DefaultSchema).HasKey(x => x.Id);
        }
    }
}

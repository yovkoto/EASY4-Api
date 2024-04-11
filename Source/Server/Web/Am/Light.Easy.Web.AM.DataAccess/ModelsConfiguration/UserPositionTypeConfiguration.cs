namespace Light.Easy.Web.Am.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Web.Am.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class UserPositionTypeConfiguration : IEntityTypeConfiguration<UserPositionType>
    {
        public void Configure(EntityTypeBuilder<UserPositionType> builder)
        {
            builder.ToTable(nameof(UserPositionType), EntityShemas.TypeSchema);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();
        }
    }
}

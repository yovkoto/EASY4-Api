namespace Light.Easy.Web.Am.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Web.Am.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class UserTanConfiguration : IEntityTypeConfiguration<UserTan>
    {
        public void Configure(EntityTypeBuilder<UserTan> builder)
        {
            builder.ToTable(nameof(UserTan), AmDbContext.DefaultSchema)
                .HasKey(x => x.Id);

            builder.HasOne(x => x.User)
                .WithMany(x => x.UserTans)
                .HasForeignKey(x => x.UserId);
        }
    }
}

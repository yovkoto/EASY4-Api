namespace Light.Easy.Web.Am.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Web.Am.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class UserPasswordHistoryConfiguration : IEntityTypeConfiguration<UserPasswordHistory>
    {
        public void Configure(EntityTypeBuilder<UserPasswordHistory> builder)
        {
            builder.ToTable(nameof(UserPasswordHistory), AmDbContext.DefaultSchema)
                .HasKey(x => x.Id);

            builder.HasOne(x => x.User)
                .WithMany(x => x.PasswordHistory)
                .HasForeignKey(x => x.UserId);
        }
    }
}

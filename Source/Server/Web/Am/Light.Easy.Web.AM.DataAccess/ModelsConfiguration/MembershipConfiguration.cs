namespace Light.Easy.Web.Am.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Web.Am.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.ToTable(nameof(Membership), AmDbContext.DefaultSchema)
                .HasKey(x => new { x.UserId, x.RoleId });

            builder.HasOne(x => x.Role)
                   .WithMany(x => x.Memberships)
                   .HasForeignKey(x => x.RoleId);

            builder.HasOne(x => x.User)
                   .WithMany(x => x.Memberships)
                   .HasForeignKey(x => x.UserId);
        }
    }
}

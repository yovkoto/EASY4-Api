namespace Light.Easy.Web.Am.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Web.Am.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable(nameof(User), AmDbContext.DefaultSchema).HasKey(x => x.Id);

            builder.HasOne(x => x.Position)
                .WithMany(x => x.Users)
                .HasForeignKey(x => x.PositionId);

            builder.HasOne(x => x.Salutation)
                .WithMany(x => x.Users)
                .HasForeignKey(x => x.SalutationId);

            builder.HasOne(x => x.UserType)
                .WithMany(x => x.Users)
                .HasForeignKey(x => x.TypeId);

            builder.HasOne(x => x.StatusType)
                .WithMany(x => x.Users)
                .HasForeignKey(x => x.StatusId);
        }
    }
}

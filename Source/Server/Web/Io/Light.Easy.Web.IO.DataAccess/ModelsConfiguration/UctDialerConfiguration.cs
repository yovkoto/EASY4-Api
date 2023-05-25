namespace Light.Easy.Web.EPM.DataAccess.ModelsConfiguration
{
    using Light.Easy.Web.IO.DataAccess;
    using Light.Easy.Web.IO.Domain.Temo;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class UctDialerConfiguration : IEntityTypeConfiguration<UctDialer>
    {
        public void Configure(EntityTypeBuilder<UctDialer> builder)
        {
            builder.ToTable(nameof(UctDialer), IoDbContext.DefaultSchema)
                .HasKey(x => x.Id);

            builder.Property(x => x.Id).ValueGeneratedOnAdd();
        }
    }
}

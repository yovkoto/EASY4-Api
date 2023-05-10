namespace Light.Easy.Web.EPM.DataAccess.ModelsConfiguration
{
    using Light.Easy.Web.IO.DataAccess;
    using Light.Easy.Web.IO.Domain.Base;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class UctDialerConfiguration : IEntityTypeConfiguration<UctDialer>
    {
        public void Configure(EntityTypeBuilder<UctDialer> builder)
        {
            builder.ToTable(nameof(UctDialer), IoDbContext.DefaultSchema);

            builder.HasKey(x => x.Id);
        }
    }
}

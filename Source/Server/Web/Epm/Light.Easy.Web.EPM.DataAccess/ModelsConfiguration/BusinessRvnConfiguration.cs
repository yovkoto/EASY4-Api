namespace Light.Easy.Web.EPM.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class BusinessRvnConfiguration : IEntityTypeConfiguration<BusinessRvn>
    {
        public void Configure(EntityTypeBuilder<BusinessRvn> builder)
        {
            builder.ToTable(nameof(BusinessRvn), EpmDbContext.DefaultSchema).HasKey(x => x.Id);
        }
    }
}

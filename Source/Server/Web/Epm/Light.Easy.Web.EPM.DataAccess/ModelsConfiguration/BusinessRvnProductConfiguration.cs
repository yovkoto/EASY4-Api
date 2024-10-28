namespace Light.Easy.Web.EPM.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class BusinessRvnProductConfiguration : IEntityTypeConfiguration<BusinessRvnProduct>
    {
        public void Configure(EntityTypeBuilder<BusinessRvnProduct> builder)
        {
            builder.ToTable(nameof(BusinessRvnProduct), EpmDbContext.DefaultSchema).HasKey(x => x.Id);
        }
    }
}

namespace Light.Easy.Osf.DataAccess.ModelsConfiguration
{
    using Light.Easy.Osf.Domain.Entities;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class LeadConfiguration : IEntityTypeConfiguration<Lead>
    {
        public void Configure(EntityTypeBuilder<Lead> builder)
        {
            builder.ToTable(nameof(Lead), OsfDbContext.DefaultSchema)
                .HasKey(x => x.Id);
        }
    }
}

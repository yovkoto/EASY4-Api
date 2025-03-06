namespace Light.Easy.Web.Am.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class ELearningConfiguration : IEntityTypeConfiguration<ELearning>
    {
        public void Configure(EntityTypeBuilder<ELearning> builder)
        {
            builder.ToTable(nameof(ELearning), AmDbContext.DefaultSchema);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();
        }
    }
}

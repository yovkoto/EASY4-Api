namespace Light.Easy.Web.EPM.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class OptionExcludeConfiguration : IEntityTypeConfiguration<OptionExclude>
    {
        public void Configure(EntityTypeBuilder<OptionExclude> builder)
        {
            builder.ToTable(nameof(OptionExclude), Brand.Schema);

            builder.HasKey(x => new { x.OptionId, x.ExcludeId });

            builder.HasOne(x => x.Option)
                   .WithMany(x => x.ExcludesOptions)
                   .HasForeignKey(x => x.OptionId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Exclude)
                   .WithMany(x => x.ExcludedByOptions)
                   .HasForeignKey(x => x.ExcludeId);
        }
    }
}

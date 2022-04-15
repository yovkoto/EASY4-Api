namespace Light.Easy.Web.EPM.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class OptionActionConfiguration : IEntityTypeConfiguration<OptionAction>
    {
        public void Configure(EntityTypeBuilder<OptionAction> builder)
        {
            builder.ToTable(nameof(OptionAction), Brand.Schema);

            builder.HasKey(x => new { x.OptionId, x.TargetId });

            builder.HasOne(x => x.Option)
                   .WithMany(x => x.OptionActions)
                   .HasForeignKey(x => x.OptionId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Target)
                   .WithMany(x => x.OptionTargetActions)
                   .HasForeignKey(x => x.TargetId);
        }
    }
}

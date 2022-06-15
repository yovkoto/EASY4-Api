namespace Light.Easy.Web.EPM.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class OptionOptionGroupConfiguration : IEntityTypeConfiguration<OptionOptionGroup>
    {
        public void Configure(EntityTypeBuilder<OptionOptionGroup> builder)
        {
            builder.ToTable(nameof(OptionOptionGroup), Brand.Schema);

            builder.HasOne(x => x.OptionGroup)
                .WithMany(x => x.OptionOptionGroups)
                .HasForeignKey(x => x.OptionGroupId);

            /*
            builder.HasOne(x => x.Option)
                .WithMany(x => x.OptionOptionGroups)
                .HasForeignKey(x => x.OptionId);
            */

            builder.HasKey(x => new { x.OptionGroupId, x.OptionId });
        }
    }
}

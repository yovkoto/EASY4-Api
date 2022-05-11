namespace Light.Easy.Web.EPM.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class OptionGroupOptionConfiguration : IEntityTypeConfiguration<OptionGroupOption>
    {
        public void Configure(EntityTypeBuilder<OptionGroupOption> builder)
        {
 
            builder.ToTable(nameof(OptionGroupOption), Brand.Schema);
            builder.HasKey(x => new { x.OptionGroupId, x.OptionId });
        }
    }
}

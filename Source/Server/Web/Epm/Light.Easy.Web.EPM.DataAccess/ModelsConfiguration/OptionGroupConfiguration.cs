namespace Light.Easy.Web.EPM.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class OptionGroupConfiguration : IEntityTypeConfiguration<OptionGroup>
    {
        public void Configure(EntityTypeBuilder<OptionGroup> builder)
        {
            builder.ToTable(nameof(OptionGroup), Brand.Schema);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();

            builder.HasOne(x => x.Option);
            builder.HasOne(x => x.Product);
            builder.HasOne(x => x.Hardware);
            builder.HasOne(x => x.Brand);

            //builder.HasMany(s => s.Options)
            //        .WithMany(c => c.OptionGroups);

            builder.HasMany(s => s.OptionOptionGroups)
                    .WithOne(c => c.OptionGroup);
        }
    }
}

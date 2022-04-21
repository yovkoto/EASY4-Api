namespace Light.Easy.Web.EPM.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Data;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class OptionRuleConfiguration : IEntityTypeConfiguration<OptionRule>
    {
        public void Configure(EntityTypeBuilder<OptionRule> builder)
        {
            builder.ToTable(nameof(OptionRule), Brand.Schema);

            builder.HasKey(x => new { x.OptionId, x.TypeId });

            builder.HasOne(x => x.Option)
                   .WithMany(x => x.OptionRules)
                   .HasForeignKey(x => x.OptionId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.RemoveSOC)
               //.HasColumnType("varchar(50)")
                   .IsRequired(false);
        }
    }
}

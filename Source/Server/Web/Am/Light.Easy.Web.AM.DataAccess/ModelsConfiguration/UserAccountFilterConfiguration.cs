namespace Light.Easy.Web.AM.DataAccess.ModelsConfiguration
{
    using Light.Easy.Web.Am.DataAccess;
    using Light.Easy.Web.Am.Domain;
    using Light.Easy.Web.AM.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class UserAccountFilterConfiguration : IEntityTypeConfiguration<UserAccountFilter>
    {
        public void Configure(EntityTypeBuilder<UserAccountFilter> builder)
        {
            builder.ToTable(nameof(UserAccountFilter), AmDbContext.DefaultSchema).HasKey(x => x.UserId);
            builder.Property(x => x.FilterValue).HasMaxLength(50);

            builder.HasOne(x => x.FilterType)
                 .WithMany(x => x.UserAccountFilter)
                 .HasForeignKey(x => x.AccountFilterTypeId);
        }
    }
}

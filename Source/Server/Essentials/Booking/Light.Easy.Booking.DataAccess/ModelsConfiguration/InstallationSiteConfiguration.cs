namespace Light.Easy.Booking.DataAccess.ModelsConfiguration
{
    using Light.Easy.Booking.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;

    public class InstallationSiteConfiguration : IEntityTypeConfiguration<InstallationSite>
    {
        public void Configure(EntityTypeBuilder<InstallationSite> builder)
        {
            builder.ToTable("InstallationSite", EntityBase.DefaultSchema);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();

            builder.HasOne(x => x.Order)
                   .WithOne(x => x.InstallationSite)
                   .HasForeignKey<InstallationSite>(x => x.OrderId);
        }
    }
}

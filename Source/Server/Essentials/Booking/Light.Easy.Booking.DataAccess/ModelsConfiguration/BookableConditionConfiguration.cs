namespace Light.Easy.Booking.DataAccess.ModelsConfiguration
{
    using Light.Easy.Booking.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class BookableConditionConfiguration : IEntityTypeConfiguration<BookableCondition>
    {
        public void Configure(EntityTypeBuilder<BookableCondition> builder)
        {
            builder.ToTable(nameof(BookableCondition), BookingDbContext.DefaultSchema);

            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd();

            builder.HasOne(x => x.Product)
                   .WithMany(x => x.Conditions)
                   .HasForeignKey(x => x.ProductId);
        }
    }
}

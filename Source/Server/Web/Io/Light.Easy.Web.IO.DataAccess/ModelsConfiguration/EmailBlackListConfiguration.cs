namespace Light.Easy.Web.IO.DataAccess.ModelsConfiguration
{
    using Light.Easy.Web.IO.Domain.Models;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class EmailBlackListConfiguration : IEntityTypeConfiguration<EmailBlackList>
    {
        public void Configure(EntityTypeBuilder<EmailBlackList> builder)
        {
            builder.ToTable(nameof(EmailBlackList), IoDbContext.DefaultSchema)
                 .HasKey(x => x.Id);

            builder.Property(x => x.Id).ValueGeneratedOnAdd();
        }
    }
}

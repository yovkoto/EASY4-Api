namespace Light.Easy.Web.EPM.DataAccess.ModelsConfiguration
{
    using Light.Easy.Osf.DataAccess;
    using Light.Easy.Osf.Domain.Entities;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class ContractSummaryConfiguration : IEntityTypeConfiguration<ContractSummary>
    {
        public void Configure(EntityTypeBuilder<ContractSummary> builder)
        {
            builder.ToTable(nameof(ContractSummary), OsfDbContext.DefaultSchema);
            builder.HasKey(x => x.ContractSummaryId);

            builder.Property(x => x.ProcessId).HasColumnType("varchar(36)");
            builder.Property(x => x.VoId).HasColumnType("varchar(8)");

            builder.Property(x => x.ContractSummaryId).HasColumnType("varchar(30)");
            builder.Property(x => x.ArchivedContractSummaryId).HasColumnType("varchar(30)");

            builder.Property(x => x.FileName).HasColumnType("varchar(260)");

            builder.Property(x => x.Request).HasColumnType("varchar(max)");
            builder.Property(x => x.Response).HasColumnType("varchar(max)");
            builder.Property(x => x.Callback).HasColumnType("varchar(max)");

            builder.Property(x => x.Context).HasColumnType("varchar(max)");

            builder.Property(x => x.Created).HasDefaultValueSql("getdate()");
        }
    }
}

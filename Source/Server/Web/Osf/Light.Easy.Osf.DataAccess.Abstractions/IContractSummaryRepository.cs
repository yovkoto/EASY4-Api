namespace Light.Easy.Osf.DataAccess.Abstractions
{
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Osf.Domain.Entities;

    public interface IContractSummaryRepository : IReadWriteRepository<ContractSummary>
    {
        ContractSummary GetByCsId(string id);
    }
}

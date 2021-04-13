namespace Light.Easy.Booking.DataAccess.Abstractions
{
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.DataAccess.Abstractions;

    public interface IContractCancellationRepository : IReadWriteRepository<ContractCancellation, string>
    {
    }
}
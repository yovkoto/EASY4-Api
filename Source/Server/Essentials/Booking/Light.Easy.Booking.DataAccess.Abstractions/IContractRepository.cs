namespace Light.Easy.Booking.DataAccess.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.DataAccess.Abstractions;

    public interface IContractRepository : IReadWriteRepository<Contract>
    {
        Task AddOptionToContract(OptionDTO option);
    }
}

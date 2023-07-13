namespace Light.Easy.Store.DataAccess.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;

    public interface IStoreService
    {
        Task<OperationResponse> InitProcess(ProcessDTO process);
    }
}

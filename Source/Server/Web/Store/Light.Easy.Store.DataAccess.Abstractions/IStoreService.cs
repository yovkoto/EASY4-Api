namespace Light.Easy.Store.DataAccess.Abstractions
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using System.Threading.Tasks;

    public interface IStoreService
    {
        Task<OperationResponse> InitProcess(ProcessDTO process);
    }
}

namespace Light.Easy.Booking.DataAccess.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Models.DTO.Booking;

    public interface ICmSupportCache
    {
        Task Process(ProcessDTO process);
    }
}
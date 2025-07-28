namespace Light.Easy.Booking.DataAccess.Abstractions
{
    using Light.Easy.Models.DTO.Booking;
    using System.Threading.Tasks;

    public interface ICmSupportCache
    {
        Task Process(ProcessDTO process);
    }
}
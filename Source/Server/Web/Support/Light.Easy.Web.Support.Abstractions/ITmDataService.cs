namespace Light.Easy.Web.Support.Abstractions
{
    using Light.Easy.Models.DTO.Booking;
    using System;
    using System.Threading.Tasks;

    public interface ITmDataService
    {
        Task<OrderDTO> GetOrder(Guid id);
    }
}

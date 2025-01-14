namespace Light.Easy.Web.Support.Abstractions
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Models.DTO.Booking;

    public interface ITmDataService
    {
        Task<OrderDTO> GetOrder(Guid id);
    }
}

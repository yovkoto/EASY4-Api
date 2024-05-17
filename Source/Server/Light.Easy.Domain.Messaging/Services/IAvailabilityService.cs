namespace Light.Easy.Domain.Messaging.Services
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Messaging.Models;

    public interface IAvailabilityService
    {
        Task<Guid> Add(AvailabilityModel model);

        Task<Guid> Update(AvailabilityModel model);
    }
}

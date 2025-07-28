namespace Light.Easy.Domain.Messaging.Services
{
    using Light.Easy.Domain.Messaging.Models;
    using System;
    using System.Threading.Tasks;

    public interface IAvailabilityService
    {
        Task<Guid> Add(AvailabilityModel model);

        Task<Guid> Update(AvailabilityModel model);
    }
}

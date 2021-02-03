namespace Light.Easy.Domain.Messaging.Requests.Brand
{
    using System;

    public interface IExipireBrandRequestInListener : IBrand
    {
        Guid ScheduleId { get; }
    }
}

using System;

namespace Light.Easy.Epos.Domain.Messaging
{
    public interface IEposStartRequestMessage<T> : IEposBaseRequestMessage<T>
    {
        Guid CorrelationId { get; set; }
    }
}

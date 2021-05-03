namespace Light.Easy.Epos.Domain.Messaging
{
    using System;

    public interface IEposStartRequestMessage<T> : IEposBaseRequestMessage<T>
    {
        Guid CorrelationId { get; set; }
    }
}

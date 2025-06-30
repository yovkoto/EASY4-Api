namespace Light.Easy.Domain.Messaging.Models
{
    using Light.Easy.Domain.Common.Interfaces;
    using System;

    public class BusOperationBase : IOperationOffspring, IBusCorrelation
    {
        public Guid OperationId { get; set; }

        public Guid CorrelationId { get; set; }
    }

    public interface IBusCorrelation
    {
        Guid CorrelationId { get; set; }
    }
}

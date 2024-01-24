namespace Light.Easy.Domain.Messaging.Models
{
    using System;
    using Light.Easy.Domain.Common.Interfaces;

    public class BusOperationBase : IOperationOffspring, IBusCorrelation
    {
        public Guid OperationId { get; set; }

        public Guid CorrelationId { get; set; }

        public string Token { get; set; }
    }

    public interface IBusCorrelation
    {
        Guid CorrelationId { get; set; }
    }
}

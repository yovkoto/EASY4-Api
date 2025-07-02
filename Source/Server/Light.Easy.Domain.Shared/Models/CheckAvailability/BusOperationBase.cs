namespace Light.Easy.Domain.Shared.Models.CheckAvailability
{
    using Light.Easy.Domain.Common.Interfaces;
    using System;

    public class BusOperationBase : IOperationOffspring
    {
        public Guid OperationId { get; set; }

        public Guid CorrelationId { get; set; }
    }
}

namespace Light.Easy.Domain.Shared.Models.CheckAvailability
{
    using Light.Easy.Domain.Common.Interfaces;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class BusOperationBase : IOperationOffspring
    {
        public Guid OperationId { get; set; }

        public Guid? CorrelationId { get; set; }
    }
}

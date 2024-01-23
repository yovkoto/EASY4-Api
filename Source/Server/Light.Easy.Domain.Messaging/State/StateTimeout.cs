namespace Light.Easy.Domain.Messaging.State
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class StateMachineTimeout
    {
        public Guid CorrelationId { get; set; }
    }
}

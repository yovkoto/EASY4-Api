namespace Light.Easy.Products.Gateway.StateMachines
{
    using Automatonymous;
    using System;
    using System.Collections.Generic;

    public class BrandRequestListener :
        SagaStateMachineInstance
    {
        public Guid CorrelationId { get; set; }

        public List<(Guid id, string isSucceeded)> BrandResponses { get; set; } = new List<(Guid id, string isSucceeded)>();

        public List<(Guid requestId, Guid? ExpirationTokenId)> ScheduleRequests { get; set; } = new List<(Guid requestId, Guid? ExpirationTokenId)>();

        public int CurrentState { get; set; }
    }
}

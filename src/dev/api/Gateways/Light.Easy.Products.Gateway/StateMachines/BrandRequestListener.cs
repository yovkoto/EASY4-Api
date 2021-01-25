namespace Light.Easy.Products.Gateway.StateMachines
{
    using Automatonymous;
    using Light.Easy.Domain.Data.DTO;
    using System;
    using System.Collections.Generic;

    public class BrandRequestListener :
        SagaStateMachineInstance
    {
        public Guid CorrelationId { get; set; }

        public List<(Guid Id, BrandDTO Brand)> BrandResponses { get; set; } = new List<(Guid Id, BrandDTO Brand)>();

        public List<(Guid RequestId, Guid? ExpirationTokenId)> ScheduleRequests { get; set; } = new List<(Guid RequestId, Guid? ExpirationTokenId)>();

        public int CurrentState { get; set; }
    }
}

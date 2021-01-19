namespace Light.Easy.Products.Gateway.StateMachines
{
    using Automatonymous;
    using Light.Easy.Domain.Data.DTO;
    using System;
    using System.Collections.Generic;

    public class Products :
        SagaStateMachineInstance
    {
        public Guid CorrelationId { get; set; }

        public int CurrentState { get; set; }

        public List<BrandDTO> BrandProducts { get; set; } = new List<BrandDTO>();
    }
}

namespace Light.Easy.Epos.Domain.Model
{
    using System;
    using Automatonymous;

    public class EposState : SagaStateMachineInstance
    {
        public Guid CorrelationId { get; set; }

        /// <summary>
        /// The operationcontext.id.
        /// </summary>
        public string OperationId { get; set; }

        public int CurrentState { get; set; }

        public Guid? ExpirationId { get; set; }
    }
}

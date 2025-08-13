namespace Light.Easy.Srg.Domain.Classes.DTO.Own.Outgoing
{
    using System;

    public class OutgoingMessageState
    {
        public bool HasAckReceived { get; set; }
        public Action SendAction { get; set; }

        public SRGOutgoingMessage OutgoingMessage { get; set; }
    }
}

namespace Light.Easy.Srg.Domain.Classes.DTO.Own.Outgoing
{
    using System;

    public class OutgoingMessageState
    {
        public bool HasAckReceived { get; set; }
        public bool HasAckSuccess { get; set; }
        public object NackFailureInfo { get; set; }
        public Action SendAction { get; set; }
    }
}

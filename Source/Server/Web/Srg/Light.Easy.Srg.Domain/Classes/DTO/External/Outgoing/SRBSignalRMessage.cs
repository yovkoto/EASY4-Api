namespace Light.Easy.Srg.Domain.Classes.DTO.External.Outgoing
{
    using Light.Easy.Srg.Domain.Classes.DTO.Own.Incoming;
    using System;

    public class SRBSignalRMessage : SRBSignalRMessageBase
    {
        public string ConnectionId { get; set; }

        public Guid WindowId { get; set; }

        public string Token { get; set; }

        public string Data
        {
            get => base.InternalData;
            set => base.InternalData = value;
        }

        public string Url { get; set; }

        public static SRBSignalRMessage FromIncomingMessage(
                                                                IncomingMessage incomingMessage,
                                                                string srbChainId,
                                                                Guid windowId,
                                                                string connectionId
                                                           )
        {
            var payload = incomingMessage.Payload;

            var result = new SRBSignalRMessage()
            {
                SRBChainId = srbChainId,
                Token = incomingMessage.Token,
                Type = incomingMessage.Type,
                ConnectionId = connectionId,
                WindowId = windowId,
                Url = incomingMessage.Url,

                Data = payload
            };

            return result;
        }
    }
}

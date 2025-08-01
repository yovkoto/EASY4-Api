namespace Light.Easy.Srg.Domain.Classes.DTO.External
{
    using Light.Easy.Domain.Common.Enums;
    using System;

    public class SRBDTOBase
    {
        public string SRBChainId { get; set; }
        public string ConnectionId { get; set; }
        public Guid WindowId { get; set; }
        public ERequestType Type { get; set; }
        public string Data { get; set; }

        public string ToLogString()
        {
            return $"Window/Connection: {WindowId}/{ConnectionId} SRB Chain: {SRBChainId}, Request type: {Type}, Data size: {Data.Length}";
        }
    }
}

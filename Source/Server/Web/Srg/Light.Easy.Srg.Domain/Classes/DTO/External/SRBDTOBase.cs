namespace Light.Easy.Srg.Domain.Classes.DTO.External
{
    using Light.Easy.Domain.Common.Enums;

    public class SRBDTOBase
    {
        public string SRBChainId { get; set; }

        public ERequestType Type { get; set; }

        public string Data { get; set; }

        public string ToLogString()
        {
            return $"SRB Chain: {SRBChainId}, Request type: {Type.ToString()}, Data size: {Data.Length}";
        }
    }
}

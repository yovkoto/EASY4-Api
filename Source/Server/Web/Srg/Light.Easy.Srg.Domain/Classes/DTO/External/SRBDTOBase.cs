namespace Light.Easy.Srg.Domain.Classes.DTO.External
{
    using Light.Easy.Domain.Common.Enums;
    using System;
    using System.Text;

    public class SRBDTOBase
    {
        public string SRBChainId { get; set; }
        public string ConnectionId { get; set; }
        public Guid WindowId { get; set; }
        public ERequestType Type { get; set; }
        public string Data { get; set; }

        public string ToLogString()
        {
            var dataSize = Data.Length;
            var dataSizeSB = new StringBuilder();

            var dataSizeKB = dataSize / 1024;
            if (dataSizeKB > 0)
            {
                var dataSizeMB = dataSizeKB / 1024;

                if (dataSizeMB > 0)
                {
                    dataSizeSB.Append($"{dataSizeMB} MB");
                }
                else
                {
                    dataSizeSB = dataSizeSB.Append($"{dataSizeKB} KB");
                }

                dataSizeSB.Append($"({dataSize} B)");
            }
            else
            {
                dataSizeSB.Append($"{dataSize} B");
            }

            return $"Window/Connection: {WindowId}/{ConnectionId} SRB Chain: {SRBChainId}\r\n Request type: {Type}, Data size: {dataSizeSB}";
        }
    }
}

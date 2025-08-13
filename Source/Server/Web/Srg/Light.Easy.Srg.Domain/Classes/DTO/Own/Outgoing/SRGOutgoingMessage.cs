namespace Light.Easy.Srg.Domain.Classes.DTO.Own.Outgoing
{
    public class SRGOutgoingMessage : SRGMessageBase
    {
        public SRGOutgoingMessagePayload Payload { get; set; }

        public string ToLogString()
        {
            //TODO: Figure out a fast way of sizing up data, or, remove the size metrics/loging altogether.

            //var dataSize = Data.Length;
            //var dataSizeSB = new StringBuilder();

            //var dataSizeKB = dataSize / 1024;
            //if (dataSizeKB > 0)
            //{
            //    var dataSizeMB = dataSizeKB / 1024;

            //    if (dataSizeMB > 0)
            //    {
            //        dataSizeSB.Append($"{dataSizeMB} MB");
            //    }
            //    else
            //    {
            //        dataSizeSB = dataSizeSB.Append($"{dataSizeKB} KB");
            //    }

            //    dataSizeSB.Append($"({dataSize} B)");
            //}
            //else
            //{
            //    dataSizeSB.Append($"{dataSize} B");
            //}

            return $"Chain: {CommunicationChainId}\r\n Request type: {Type}";
        }
    }
}

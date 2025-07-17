namespace Light.Easy.Srg.Domain.Classes.DTO
{
    public class CommunicationIdentifier
    {
        public string WindowId { get; set; }
        public string CommunicationChainId { get; set; }

        public string UniqueKey { get; }

        public CommunicationIdentifier(string windowId, string communicationChainId)
        {
            this.WindowId = windowId;
            this.CommunicationChainId = communicationChainId;

            this.UniqueKey = $"{windowId}_{communicationChainId}";
        }
    }
}

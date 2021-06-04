namespace Light.Easy.Domain.Common.Configuration
{
    public enum EMessageDataType
    {
        InMemory,
        AzureBlob
    }

    public class MessageData
    {
        public EMessageDataType Type { get; set; }

        public string ConString { get; set; }

        public string ContainerName { get; set; }
    }
}

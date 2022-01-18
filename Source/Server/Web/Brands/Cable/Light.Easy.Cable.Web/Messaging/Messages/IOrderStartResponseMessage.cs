namespace Light.Easy.Cable.Web.Messaging.Messages
{
    public interface IOrderStartResponseMessage : ISendOrderDocumentsResponse
    {
        public string Error { get; set; }
    }
}

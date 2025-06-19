namespace Light.Easy.Web.IO.Domain.Messages
{
    public interface ISmsRequest
    {
        string Receiver { get; }

        string Text { get; }
    }
}

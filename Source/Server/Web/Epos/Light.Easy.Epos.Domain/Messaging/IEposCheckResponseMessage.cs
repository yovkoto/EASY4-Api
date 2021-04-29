namespace Light.Easy.Epos.Domain.Messaging
{
    public interface IEposCheckResponseMessage
    {
        EposRequestSettings Settings { get; set; }
    }
}

namespace Light.Easy.Epos.Domain
{
    public interface IEposRequest
    {
        string OrderId { get; }

        RequestSettings Settings { get;}
        
    }
}

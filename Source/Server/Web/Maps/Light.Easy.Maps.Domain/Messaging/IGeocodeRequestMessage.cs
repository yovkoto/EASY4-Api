namespace Light.Easy.Maps.Domain.Messaging
{
    public interface IGeocodeRequestMessage
    {
        string City { get; set; }

        string Zip { get; set; }

        string Street { get; set; }
    }
}

namespace Light.Easy.Maps.Domain
{
    public class GeocodeRequest : Messaging.IGeocodeRequestMessage
    {
        public string City { get; set; }
        public string Zip { get; set; }
        public string Street { get; set; }
    }
}

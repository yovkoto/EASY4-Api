namespace Light.Easy.Maps.Domain.Messaging
{
    public class GeocodeRequest
    {
        public string City { get; set; }

        public string Zip { get; set; }

        public string Street { get; set; }
    }
}

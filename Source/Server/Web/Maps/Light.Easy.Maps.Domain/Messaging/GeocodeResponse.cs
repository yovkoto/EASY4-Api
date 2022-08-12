namespace Light.Easy.Maps.Domain.Messaging
{
    public class GeocodeResponse
    {
        public GeocodeResponse()
        {
            this.IsFound = false;
        }

        public float? Latitude { get; set; }

        public float? Longitude { get; set; }

        public bool IsFound { get; set; }
    }
}

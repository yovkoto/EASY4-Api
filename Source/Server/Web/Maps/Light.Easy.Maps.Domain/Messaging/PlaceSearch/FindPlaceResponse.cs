namespace Light.Easy.Maps.Domain.Messaging.PlaceSearch
{
    public class FindPlaceResponse
    {
        public bool IsFound { get; set; }

        public string[] FormattedAddresses { get; set; }
    }
}

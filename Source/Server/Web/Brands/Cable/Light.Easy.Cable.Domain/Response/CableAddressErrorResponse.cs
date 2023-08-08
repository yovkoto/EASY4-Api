namespace Light.Easy.Cable.Domain.Response
{
    public class CableAddressErrorResponse
    {
        public string type { get; set; }

        public string title { get; set; }

        public int status { get; set; }

        public string detail { get; set; }

        public string request_id { get; set; }
    }
}

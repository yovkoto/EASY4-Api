namespace Light.Easy.Cable.Domain.Response
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class CableAddressErrorResponse
    {
        public string type { get; set; }
        public string title { get; set; }
        public int status { get; set; }
        public string detail { get; set; }
        public string request_id { get; set; }
    }
}

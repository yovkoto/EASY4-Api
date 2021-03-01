using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Common.Models
{
    /*
        {"type":"http:\\\/\\\/www.w3.org\\\/Protocols\\\/rfc2616\\\/rfc2616-sec10.html",
        "title":"Internal Server Error","status":500,"detail":"Unknown ServiceAddresses Error","request_id":"70e7d067-2e90-40d8-b261-89601f2161c5"}

        {"status":400,"title":"SumsFacade: ValidateAddress returned error",
        "type":"http://www.w3.org/Protocols/rfc2616/rfc2616-sec10.html","detail":{"code":204,"title":"Adresse korrigiert","text":"","corrected_address":{"street":"Riehler Str.","zip":"50668","city":"Köln","house_number":"12"}},"context":{"magma_transaction_id":"MA_dVXIo0z4","transaction_id":"674c94f9-82e9-4131-b6a5-38680dba7a37"}}
    */
    public class ApiError
    {
        public string type { get; set; }

        public int status { get; set; }

        public string title { get; set; }

        public ApiErrorDetail detail { get; set; }
    }

    public class ApiErrorDetail
    { 
        public int code { get; set; }

        public string title { get; set; }

        public string text { get; set; }
    }
}

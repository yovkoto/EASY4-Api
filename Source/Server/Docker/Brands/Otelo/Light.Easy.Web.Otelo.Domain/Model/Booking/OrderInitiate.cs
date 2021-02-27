using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Booking
{
    public class OrderInitiate : Order
    {
    }

    /// <summary>
    /// response data for <see cref="OrderInitiate"></see>
    /// </summary>
    public class OrderInitiateProcess { 
        [JsonProperty("process_id")]
        public string processId { get; set; }

        [JsonProperty("created_contract_documents")]
        public CreatedContractDocumets documents { get; set; }
    }
}

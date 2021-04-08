using Light.Easy.Domain.Common.Interfaces;
using Light.Easy.Domain.Data.DTO.Base;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    public enum EEmailConfirmationStatus
    {
        CREATED, REMINDED, VALIDATED, NOT_VALIDATED, NO_PROCESS_FOUND
    }

    public class EmailConfirmation : BaseModelContext<string> , IContainsError
    {
        [JsonProperty("email_validation_status")]
        [JsonConverter(typeof(StringEnumConverter))]
        public EEmailConfirmationStatus status { get; set; }

        public string email { get; set; }

        public string token { get; set; }

        [JsonProperty("client_customer_id")]
        public string customerId { get; set; }

        public string birthdate { get; set; }

        [JsonProperty("solicitor_id")]
        public string solicitorId { get; set; }
    }
}

namespace Light.Easy.Domain.Shared.Models
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Models.Base;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;
    using System.Collections.Generic;
    using static Light.Easy.Domain.Common.Constants;

    public class Address : BaseModel<string>
    {
        public string Street { get; set; }
        public string Nr { get; set; }
        public string Nre { get; set; }
        public string Zip { get; set; }
        public string City { get; set; }

        public string District { get; set; }

        //[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string HouseNumberExtra { get { return this.Nre; } set { this.Nre = value; } }

        public string HouseNumber { get { return this.Nr; } set { this.Nr = value; } }

        public string Zipcode { get; set; }

        public string Void { get; set; }
    }

    public class ValidateAddressModel : PersonOtelo
    {
        public List<Address> address { get; set; }
        public EApiKeyType apiKey { get; set; }
    }

    public enum EPersonTypeValidation
    {
        DELIVERY, BILLING
    }

    public enum EGenderOtelo
    {
        MALE, FEMALE
    }

    public class PersonOtelo : PersonOteloBase
    {
        [JsonProperty("tariff_identifier")]
        public int TariffIdentifier { get; set; }

        [JsonProperty("retailer_id")]
        public string RetailerId { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public EMarket Market { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public EPersonTypeValidation Type { get; set; }
    }

    public class PersonOteloBase
    {
        [JsonConverter(typeof(StringEnumConverter))]
        public EGenderOtelo Gender { get; set; }

        [JsonProperty("academic_title")]
        public string AcademicTitle { get; set; }

        [JsonProperty("first_name")]
        public string Firstname { get; set; }

        [JsonProperty("last_name")]
        public string Surname { get; set; }

        [JsonProperty("birth_date")]
        public string BirthDate { get; set; }
    }
}

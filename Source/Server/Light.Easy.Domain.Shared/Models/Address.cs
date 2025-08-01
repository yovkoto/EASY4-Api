namespace Light.Easy.Domain.Shared.Models
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Models.Base;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class Address : BaseModel<string>, IHasBrand, IHasAddress
    {
        [Required]
        public string Street { get; set; }

        //[Required]
        public string Nr { get; set; }

        // [Required]
        public string Nre { get; set; }

        [Required]
        public string Zip { get; set; }

        [Required]
        public string City { get; set; }

        // [Required]
        public string District { get; set; }

        // [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string HouseNumberExtra
        {
            get { return this.Nre; }
            set { this.Nre = value; }
        }

        public string Supplement
        {
            get => this.Nre;
            set => this.Nre = value;
        }

        /// <summary>
        /// in address validate for cable / papi we cannot map the response recieved from the external cable service.
        /// </summary>
        [JsonProperty("house_number")]
        public string HouseNumber
        {
            get { return this.Nr; }
            set { this.Nr = value; }
        }

        public string Zipcode { get; set; }

        // [Required]
        public string Void { get; set; }

        public string AddressId { get; set; }

        public string Brand { get; set; }
    }

    public class AddressResponse : Address
    {
        public AddressResponse()
        {
            this.Childs = new List<Address>();
        }

        public bool Corrected { get; set; }

        public string ErrorText { get; set; }

        public List<Address> Childs { get; set; }
    }

    public class ValidateAddressResponse
    {
        public List<AddressResponse> Addresses { get; set; }
    }

    public enum EPersonTypeValidation
    {
        DELIVERY,
        BILLING
    }

    public enum EGenderOtelo
    {
        MALE,
        FEMALE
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

namespace Light.Easy.Domain.Shared.Models
{
    using Light.Easy.Domain.Shared.Models.Base;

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
}

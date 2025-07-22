namespace Light.Easy.Osf.Domain.AddressModels
{
    using Light.Easy.Osf.Domain.Base;

    public class AddressRequestModel : BaseOsfRequestModel
    {
        public string street { get; set; }

        public string city { get; set; }

        public string zip { get; set; }

        public string streetNumber { get; set; }
    }
}

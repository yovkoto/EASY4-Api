namespace Light.Easy.Osf.Domain.BundleModels
{
    public class BundleGigaKombiModel : BundleRequestModel
    {
        public string Msisdn { get; set; }

        public Easy.Domain.Shared.Models.Tree Selection { get; set; }
    }
}

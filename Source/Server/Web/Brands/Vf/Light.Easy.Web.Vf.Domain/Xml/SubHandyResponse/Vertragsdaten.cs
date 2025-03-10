namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse
{
    using Light.Easy.Domain.Common.Vodafone;
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels;
    using System;

    [Serializable()]
    public class Vertragsdaten
    {
        public string Rahmenvertrag { get; set; }
        public string AktuellerTarif { get; set; }

        public string Tarifoption { get; set; }

        public string Ausfuehrungsdatum { get; set; }

        public string Empfehlung { get; set; }

        public string SIMSwapHint { get; set; }

        public string LetzterErwerb { get; set; }

        public string NaechsterErwerb { get; set; }

        public MobileNumber PartnerkarteMoeglichZu { get; set; }

        public string CurrentProlongation { get; set; }
    }
}

namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse
{
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels;
    using System;

    [Serializable]
    public class EligibilityStatus
    {
        public Gruen_ErwerbMoeglich Gruen_ErwerbMoeglich { get; set; }
        public Gelb_ErwerbMoeglichMitTarifwechsel Gelb_ErwerbMoeglichMitTarifwechsel { get; set; }
        public Rot_ErwerbNichtMoeglich Rot_ErwerbNichtMoeglich { get; set; }
        public ErwerbMitAddedRuntimeMoeglich ErwerbMitAddedRuntimeMoeglich { get; set; }
    }
}

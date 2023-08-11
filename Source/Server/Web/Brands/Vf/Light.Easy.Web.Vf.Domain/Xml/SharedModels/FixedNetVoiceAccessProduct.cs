namespace Light.Easy.Web.Vf.Domain.Xml.SharedModels
{
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels.Constants;
    using System;

    [Serializable]
    public class FixedNetVoiceAccessProduct
    {
        public BlockCalls block0900 { get; set; }
        public BlockCalls blockNonEU { get; set; }
        public BlockCalls blockForeignCountry { get; set; }
    }
}

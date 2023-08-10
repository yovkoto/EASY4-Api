namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi
{
    using System;

    [Serializable]
    public class FixedNetPhoneNumber
    {
        public string areaCode { get; set; }
        public string localNumber { get; set; }

        public string ToString(string separator = "") => 
            string.Format("{0}{1}{2}", this.areaCode, separator, this.localNumber);
    }
}

namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi
{
    using System;

    [Serializable]
    public class MobilePhoneNumber
    {
        public string prefix { get; set; }

        public string localNumber { get; set; }

        public string ToString(string separator = "") => 
            string.Format("{0}{1}{2}", this.prefix, separator, this.localNumber);
    }
}

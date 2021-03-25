namespace Light.Easy.Web.Cable.Domain.Model
{
    using System.Collections.Generic;

    public class PhoneNumbers
    {
        public PhoneNumber privatePhoneNumber { get; set; }
        public PhoneNumber mobilePhoneNumber { get; set; }
        public string callBackTime { get; set; }
    }

    public class PhoneNumber
    {
        public string areaCode { get; set; }
        public string extension { get; set; }

        /// <summary>
        /// used for portation
        /// </summary>
        public List<string> extensions { get; set; }
    }
}

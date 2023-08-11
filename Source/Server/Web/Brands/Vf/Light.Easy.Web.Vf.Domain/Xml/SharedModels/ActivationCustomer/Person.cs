namespace Light.Easy.Web.Vf.Domain.Xml.SharedModels.ActivationCustomer
{
    using Light.Easy.Domain.Common.Enums;
    using System;

    [Serializable]
    public class Person
    {
        public ESalutation salutation { get; set; }
        public string firstname { get; set; }
        public string surname { get; set; }
        public DateTime birthday { get; set; }
        public string title { get; set; }

        public string fullName => 
            string.Format("{0} {1}", this.firstname, this.surname);
    }
}

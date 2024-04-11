namespace Light.Easy.Web.Vf.Domain.Xml.SharedModels.ActivationCustomer
{
    using System;
    using System.ComponentModel.DataAnnotations;

    [Serializable]
    public class PersonAndAddress
    {
        public CustomerAddress address { get; set; }
        public Person person { get; set; }
        public Tel tel { get; set; }

        [MaxLength(5)]
        public string callbackTime { get; set; }
        public DateTime deliveryDate { get; set; }
    }
}

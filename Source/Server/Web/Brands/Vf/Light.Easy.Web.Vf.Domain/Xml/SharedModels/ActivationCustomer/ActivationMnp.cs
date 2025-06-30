namespace Light.Easy.Web.Vf.Domain.Xml.SharedModels.ActivationCustomer
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels.Constants;
    using System;
    using System.ComponentModel.DataAnnotations;

    [Serializable]
    public class ActivationMnp
    {
        public string network { get; set; }
        public string provider { get; set; }
        public bool differentCustomer { get; set; }
        public bool differentCustomerCD { get; set; }
        public ESalutation salutation { get; set; }
        public ECustomerType customerType { get; set; }
        public ECustomerType customerTypeVFBusiness { get; set; }
        public string firmaName { get; set; }
        public string firstname { get; set; }
        public string surname { get; set; }
        public DateTime birthday { get; set; }
        public int? wasPreviousCustomerBusiness { get; set; }
        public PersonAndAddress accessOwner { get; set; }

        [MaxLength(20)]
        public string customerNr { get; set; }
        public DateTime contractEndDate { get; set; }
        public DateTime cancellationDate { get; set; }
        public ESIMCardType simCardType { get; set; } = ESIMCardType.Nano;
        public int countNumbers { get; set; }
        public ENumberPortingType numberPortingType { get; set; }
        // added for belatedPortation easy4
        public DateTime? portingDate { get; set; }
        public EPortationType portingType { get; set; }
        public string portingNumber { get; set; }
        public bool consent { get; set; }
        public Guid id { get; set; }
        public string fullname => string.Format("{0} {1}", this.firstname, this.surname);
    };
}

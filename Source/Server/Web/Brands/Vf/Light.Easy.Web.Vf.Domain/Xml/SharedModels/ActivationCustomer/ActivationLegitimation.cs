namespace Light.Easy.Web.Vf.Domain.Xml.SharedModels.ActivationCustomer
{
    using System.ComponentModel.DataAnnotations;
    using System;
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels.Constants;

    [Serializable]
    public class ActivationLegitimation
    {
        public EIDCardType type { get; set; }

        [MaxLength(10, ErrorMessageResourceName = "FieldLengthMaxErrMsgFormat", ErrorMessageResourceType = typeof(Validation))]
        public string id { get; set; }
        public string authority { get; set; }
        public DateTime? validFrom { get; set; }
        public DateTime? validTo { get; set; }
        public string atNumber { get; set; }
        public DateTime? atDate { get; set; }
        public bool? legitimationConsent { get; set; }
        public int documentTypeCallYa { get; set; } //IdCardOptions
    };
}

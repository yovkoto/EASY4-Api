namespace Light.Easy.Web.Vf.Domain.Xml.SharedModels.ActivationCustomer
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels.Constants;
    using System.ComponentModel.DataAnnotations;

    public class ActivationPayment : PaymentBase
    {
        public CustomerAddress billAddress { get; set; }
        public EActionAddressType addressType { get; set; }
        public EPayment paymentType { get; set; }
        public string media { get; set; }

        public bool? prefillOSFOnce { get; set; }

        [MaxLength(16)]
        [MinLength(1)]
        public string ccNumber { get; set; }
        public string ccMonth { get; set; }
        public string ccYear { get; set; }

        [MaxLength(30)]
        public string ccBank { get; set; }
    };
}

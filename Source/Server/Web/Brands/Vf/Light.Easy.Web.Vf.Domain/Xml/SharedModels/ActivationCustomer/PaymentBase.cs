namespace Light.Easy.Web.Vf.Domain.Xml.SharedModels.ActivationCustomer
{
    using System.ComponentModel.DataAnnotations;
    using IbanNet;
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels.Iban;

    public class PaymentBase
    {
        // todo: (sm 2022-04-28) -> (gp) Iban 
        [Iban(ErrorMessageResourceName = "IBANInvalid", ErrorMessageResourceType = typeof(Validation))]
        public string iban { get; set; }

        public string bic { get; set; }

        [Required(ErrorMessageResourceName = "RequiredFiled", ErrorMessageResourceType = typeof(Validation))]
        public string owner { get; set; }
    }
}

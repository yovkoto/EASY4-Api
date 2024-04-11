namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi
{
    using System;

    [Serializable]
    public class CreditCard
    {
        public string creditCardNumber { get; set; }

        public CreditCardValdiity validUntil { get; set; }

        public string creditInstitution { get; set; }
    }
}

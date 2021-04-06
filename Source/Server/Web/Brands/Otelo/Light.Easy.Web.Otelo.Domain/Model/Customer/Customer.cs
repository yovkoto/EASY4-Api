namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Web.Otelo.Domain.Model.Base;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    public class Customer : Base.Person
    {
        [JsonProperty("contact_number")]
        public string contactNumber { get; set; }

        [JsonProperty("customer_id")]
        public string customerId { get; set; }

        public Base.Address address { get; set; }

        public string email { get; set; }

        public string password { get; set; }

        [JsonProperty("security_question")]
        public string securityQuestion { get; set; }

        [JsonProperty("security_answer")]
        public string securityAnswer { get; set; }

        public Contract contract { get; set; }

        [JsonProperty("customer_context")]
        public Context context { get; set; }
    }

    public class CustomerUpdate
    {
        public string email { get; set; }
    }

    public class CustomerUpdatePhone
    {
        //[JsonProperty("phone_number")]
        public string phoneNumber { get; set; }
    }

    public class CustomerUpdatePayment : Payment
    {
        //public string msisdn { get; set; }
    }

    public class CustomerUpdateAddress
    {
        public string email { get; set; }
    }

    public class Context
    {
        [JsonConverter(typeof(StringEnumConverter))]
        public EMarket market { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public EBrandOtelo brand { get; set; }
    }

    public enum EBrandOtelo
    {
        OTELO, BILD, LIDL, FYVE, SMILE, PRO7, EDEKA, ROSSMANN, MOBI, PHONEHOUSE, KABEL, PUREMOBILE, SIMON
    }

    public enum EContractStatus
    {
        CREATED, ACTIVE, TERMINATED_BY_SYSTEM, DISMISSED_BY_CUSTOMER, CANCELLED
    }

    public class Contract
    {
        [JsonProperty("contract_id")]
        public string contractId { get; set; }

        public string msisdn { get; set; }

        public string imei { get; set; }

        [JsonProperty("dismissal_date")]
        public string dismissalDate { get; set; }

        [JsonProperty("next_possible_dismissal_date")]
        public string nextDismissalDate { get; set; }

        [JsonProperty("termination_date")]
        public string terminationDate { get; set; }

        public EContractStatus status { get; set; }

        [JsonProperty("payment_model")]
        public EPaymentModel paymentModel { get; set; }
    }
}

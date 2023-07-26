namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    using System;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Web.Otelo.Domain.Model.Base;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    public class Customer : Base.Person
    {
        [JsonProperty("contact_number")]
        public string ContactNumber { get; set; }

        [JsonProperty("customer_id")]
        public string CustomerId { get; set; }

        public Base.Address Address { get; set; }

        public string Email { get; set; }

        public string Password { get; set; }

        [JsonProperty("security_question")]
        public string SecurityQuestion { get; set; }

        [JsonProperty("security_answer")]
        public string SecurityAnswer { get; set; }

        public Contract Contract { get; set; }

        [JsonProperty("customer_context")]
        public new Context Context { get; set; }

        [JsonIgnore]
        public DateTime Birthday
        {
            get
            {
                if (this.BirthDate.IsDate())
                {
                    return DateTime.Parse(this.BirthDate);
                }

                return new DateTime(1900, 1, 1);
            }

            set
            {
                if (value.IsDate())
                {
                    this.BirthDate = value.ToString(Defaults.DefaultDateFormatIso);
                }
            }
        }
    }

    public class CustomerUpdate
    {
        public string Email { get; set; }
    }

    public class CustomerUpdatePhone
    {
        // [JsonProperty("phone_number")]
        public string PhoneNumber { get; set; }
    }

    public class CustomerUpdatePayment : Payment
    {
        // public string msisdn { get; set; }
    }

    public class CustomerUpdateAddress
    {
        public string Email { get; set; }
    }

    public class Context
    {
        [JsonConverter(typeof(StringEnumConverter))]
        public EMarket Market { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        public EBrandOtelo Brand { get; set; }
    }

    public enum EBrandOtelo
    {
        OTELO,
        BILD,
        LIDL,
        FYVE,
        SMILE,
        PRO7,
        EDEKA,
        ROSSMANN,
        MOBI,
        PHONEHOUSE,
        KABEL,
        PUREMOBILE,
        SIMON
    }

    public enum EContractStatus
    {
        CREATED,
        ACTIVE,
        TERMINATED_BY_SYSTEM,
        DISMISSED_BY_CUSTOMER,
        CANCELLED
    }

    public class Contract
    {
        [JsonProperty("contract_id")]
        public string ContractId { get; set; }

        public string Msisdn { get; set; }

        public string Imei { get; set; }

        [JsonProperty("dismissal_date")]
        public string DismissalDate { get; set; }

        [JsonProperty("next_possible_dismissal_date")]
        public string NextDismissalDate { get; set; }

        [JsonProperty("termination_date")]
        public string TerminationDate { get; set; }

        public EContractStatus Status { get; set; }

        [JsonProperty("payment_model")]
        public EPaymentModel PaymentModel { get; set; }
    }
}

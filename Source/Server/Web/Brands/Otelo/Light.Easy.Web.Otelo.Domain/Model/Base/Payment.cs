
namespace Light.Easy.Web.Otelo.Domain.Model.Base
{
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    public enum EPaymentModel
    {
        PREPAID, POSTPAID
    }

    public enum EOteloPaymentType
    {
        PayPal,
        CreditCard,
        BankAccount,
        OnAccount,
        OnAccountWithPrepayment,
        PrePayment
    }

    public class Payment
    {
        [JsonConverter(typeof(StringEnumConverter))]
        public EOteloPaymentType type { get; set; }

        public string iban { get; set; }
        public string owner { get; set; }
    }
}

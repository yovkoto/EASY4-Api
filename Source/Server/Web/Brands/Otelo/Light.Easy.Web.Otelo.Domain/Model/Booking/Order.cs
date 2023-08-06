namespace Light.Easy.Web.Otelo.Domain.Model.Booking
{
    using Light.Easy.Web.Otelo.Domain.Model.Mnp;
    using Light.Easy.Web.Otelo.Domain.Model.Store;
    using Newtonsoft.Json;

    public enum EOrderType
    {
        order,
        preactive,
        mnp,
        updateContract,
        belatedMnp,
        service,
        serviceCancel
    }

    public class Order
    {
        [JsonIgnore]
        public EOrderType OrderType { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Product Product { get; set; }

        public Customer.Customer Customer { get; set; }

        public Customer.Identification Identification { get; set; }

        [JsonProperty("deferred_identification")]
        public Customer.Identification DeferredIdentification { get; set; }

        [JsonProperty("retailer_identification")]
        public Customer.Identification RetailerIdentification { get; set; }

        public Base.Payment Payment { get; set; }

        public Consent.OrderingConsent Consent { get; set; }

        [JsonProperty("delivery_type")]
        public Delivery.Delivery Delivery { get; set; }

        public Topup topup { get; set; }

        [JsonProperty("itemised_bill")]
        public Billing.Bill Bill { get; set; }

        [JsonProperty("order_context")]
        public ProductOrderContext OrderContext { get; set; }

        [JsonProperty("product_order_context")]
        public ProductOrderContext ProductOrderContext { get; set; }

        [JsonProperty("mobile_number_portability")]
        public Portation Mnp { get; set; }

        [JsonProperty("preactive_card_authentication")]
        public ActivationCheckRemote PreactiveAuthentication { get; set; }
    }
}

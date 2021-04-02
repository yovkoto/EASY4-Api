namespace Light.Easy.Web.Otelo.Domain.Model.Booking
{
    using Light.Easy.Web.Otelo.Domain.Model.Mnp;
    using Light.Easy.Web.Otelo.Domain.Model.Store;
    using Newtonsoft.Json;

    public enum EOrderType
    { 
        order, preactive, mnp, updateContract, belatedMnp, service
    }

    public class Order
    {
        [JsonIgnore]
        public EOrderType orderType { get; set; }

        public Product product { get; set; }

        public Customer.Customer customer { get; set; }

        public Customer.Identification identification { get; set; }

        [JsonProperty("deferred_identification")]
        public Customer.Identification deferredIdentification { get; set; }

        [JsonProperty("retailer_identification")]
        public Customer.Identification retailerIdentification { get; set; }

        public Base.Payment payment { get; set; }

        public Consent.OrderingConsent consent { get; set; }

        [JsonProperty("delivery_type")]
        public Delivery.Delivery delivery { get; set; }

        public Topup topup { get; set; }

        [JsonProperty("itemised_bill")]
        public Billing.Bill bill { get; set; }

        [JsonProperty("order_context")]
        public ProductOrderContext orderContext { get; set; }

        [JsonProperty("product_order_context")]
        public ProductOrderContext productOrderContext { get; set; }

        [JsonProperty("mobile_number_portability")]
        public Portation mnp { get; set; }

        [JsonProperty("preactive_card_authentication")]
        public ActivationCheckRemote preactiveAuthentication { get; set; }
    }
}

using Light.Easy.Web.Otelo.Domain.Model.Store;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Booking
{
    public class Order
    {
        public Product product { get; set; }

        public Customer.Customer customer { get; set; }

        public Customer.Identification identification { get; set; }

        [JsonProperty("deferred_identification")]
        public Customer.Identification deferredIdentification { get; set; }

        [JsonProperty("retailer_identification")]
        public Customer.Identification retailerIdentification { get; set; }

        public Payment.Payment payment { get; set; }

        public Consent.Consent consent { get; set; }

        [JsonProperty("delivery_type")]
        public Delivery.Delivery delivery { get; set; }

        public Topup topup { get; set; }

        [JsonProperty("itemised_bill")]
        public Billing.Bill bill { get; set; }

        [JsonProperty("order_context")]
        public ProductOrderContext orderContext { get; set; }

        [JsonProperty("mobile_number_portability")]
        public MobileNumberPortation mnp { get; set; }
    }







}

namespace Light.Easy.Web.Cable.Domain.Model
{
    public class Delivery
    {
        public string deliveryDate { get; set; }
        public DeliveryAddress deliveryAddress { get; set; }
    }

    public class DeliveryAddress
    {
        public NameSalutation name { get; set; }
        public Address postalAddress { get; set; }
    }
}

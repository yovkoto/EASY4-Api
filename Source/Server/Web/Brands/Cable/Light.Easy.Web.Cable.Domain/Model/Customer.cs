namespace Light.Easy.Web.Cable.Domain.Model
{
    public class Customer
    {
        /// <summary>
        /// Address id from availability, used for orderings
        /// </summary>
        public string addressId { get; set; }

        public Person person { get; set; }
    }
}

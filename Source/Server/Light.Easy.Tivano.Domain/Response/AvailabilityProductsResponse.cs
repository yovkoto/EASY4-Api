namespace Light.Easy.Tivano.Domain.Response
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class AvailabilityProductsResponse
    {
        public List<ProductsWithDetail> productswithdetails { get; set; }
    }

    public class ProductsWithDetail
    {
        public string SKU { get; set; }
        public string address { get; set; }
        public object bandwidth { get; set; }
        public object basePrice { get; set; }
        public object contractDuration { get; set; }
        public bool csRequired { get; set; }
        public object description { get; set; }
        public object details { get; set; }
        public DateTime expires { get; set; }
        public string id { get; set; }
        public string name { get; set; }
        public string vo { get; set; }
    }

}

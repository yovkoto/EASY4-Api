namespace DemoData.OLD
{
    using System.Collections.Generic;
    using static Light.Easy.Domain.Common.Constants;

    public class Addresses
    {
        public static List<DemoAddress> data => new List<DemoAddress>()
        {
            new DemoAddress()
            {
                key = "forall",
                brands = BrandKeys.All,
                address = new Light.Easy.Web.Otelo.Domain.Model.Base.Address()
                {
                    Street = "Vogelsanger Str.", Nr = "126", Zip = "50823", City = "Köln"
                }
            },
            new DemoAddress()
            {
                key = "forall",
                brands = BrandKeys.All,
                address = new Light.Easy.Web.Otelo.Domain.Model.Base.Address()
                {
                    Street = "Schillstr.", Nr = "3", Zip = "66113", City = "Saarbruken"
                }
            },
        };

        public class DemoAddress
        {
            public string key { get; set; }

            public List<string> brands { get; set; }

            public Light.Easy.Web.Otelo.Domain.Model.Base.Address address { get; set; }
        }
    }
}

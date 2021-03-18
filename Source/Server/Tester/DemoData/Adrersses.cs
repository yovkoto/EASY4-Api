using System;
using System.Collections.Generic;
using System.Text;
using static Light.Easy.Domain.Common.Constants;

namespace DemoData
{
    public class Addresses
    {
        public static List<DemoAddress> data => new List<DemoAddress>() {
            new DemoAddress() {
                key="forall",
                brands = BrandKeys.All,
                address = new Light.Easy.Web.Otelo.Domain.Model.Base.Address() {
                    street = "Vogelsanger Str.",nr = "126",zip = "50823",city = "Köln"
                }
            },
            new DemoAddress() {
                key="forall",
                brands = BrandKeys.All,
                address = new Light.Easy.Web.Otelo.Domain.Model.Base.Address() {
                    street = "Schillstr.", nr = "3", zip = "66113", city = "Saarbruken"
                }
            },
        };

        public class DemoAddress { 
            public string key { get; set; }
            public List<string> brands { get; set; }
            public Light.Easy.Web.Otelo.Domain.Model.Base.Address address { get; set; }
        };
    }
}

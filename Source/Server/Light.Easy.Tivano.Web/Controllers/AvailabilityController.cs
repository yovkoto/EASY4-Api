namespace Light.Easy.Tivano.Web.Controllers
{
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Tivano.Domain.Response;
    using Microsoft.AspNetCore.Mvc;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using System.Xml;

    [ApiController]
    [Route("[controller]")]
    public class AvailabilityController : EasyBaseController
    {
        [HttpGet("{voId}/{zip}/{city}/{street}/{nr}")]
        public async Task<IActionResult> Get(string voId, string zip, string city, string street, string nr)
        {
            // tasks:
            // req as bus 
            // hide cridentials in appsettings etc
            //on int only 5 addresses work eventually use params from the body
            //make the req like kabel
            //zipcode=63868&street=Turmstr.&houseNumber=9&city=München&district=&houseNumberExtra=

            string url = "https://vodafone-kdg-rc.tivano.net/eshop/restapi/products-with-details/97564551/01109/Dresden/Heideweg/5";
            var test = new AvailabilityProductsResponse();
            test.productsWithDetails = new List<ProductsWithDetail>();



            var res = NetHelper.Run(new NetRequest()
            {
                Url = url,
                Headers = new Dictionary<string, string>() {
                    { "Authorization", "Basic OTc1NjQ1NTE6WlN4Q21TWUVFMVVKNjRpMU9LMkc=" }
                }
            });

            if (res.StatusCode == System.Net.HttpStatusCode.OK)
            {
               test = JsonConvert.DeserializeObject<AvailabilityProductsResponse>(res.Raw);
            }



            return Ok(test);
        }

        
    }
}

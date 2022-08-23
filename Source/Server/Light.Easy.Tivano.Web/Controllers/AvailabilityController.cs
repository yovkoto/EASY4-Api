namespace Light.Easy.Tivano.Web.Controllers
{
    using Light.Easy.Domain.Web.Mvc;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;

    [Route("[controller]")]
    public class AvailabilityController : EasyBaseController
    {
        [HttpGet("getavailability/{voId}")]
        public async Task<IActionResult> GetAvailability(string voId) 
        {

            string xml = "&lt;root>abc</root>";
            string url = "https://vodafone-kdg-rc.tivano.net/eshop/restapi/products-with-details/97564551/01109/Dresden/Heideweg/5";
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
            req.Headers.Add("Authorization", "Basic OTc1NjQ1NTE6WlN4Q21TWUVFMVVKNjRpMU9LMkc=");

           

            //string s = "id="+Server.UrlEncode(xml);
            byte[] requestBytes = System.Text.Encoding.ASCII.GetBytes(xml);
            req.Method = "GET";
            req.ContentType = "text/xml;charset=utf-8";
            req.ContentLength = requestBytes.Length;
            Stream requestStream = req.GetRequestStream();
            requestStream.Write(requestBytes, 0, requestBytes.Length);
            requestStream.Close();




            HttpWebResponse res = (HttpWebResponse)req.GetResponse();
            StreamReader sr = new StreamReader(res.GetResponseStream(), System.Text.Encoding.Default);
            string backstr = sr.ReadToEnd();

            sr.Close();
            res.Close();


            return Ok();
        }
    }
}

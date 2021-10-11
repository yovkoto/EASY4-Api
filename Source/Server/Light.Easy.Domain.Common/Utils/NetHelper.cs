namespace Light.Easy.Domain.Shared.Utils
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Net;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Text;
    using System.Threading.Tasks;

    public class NetHelper
    {
        static void AppendHeaders(HttpWebRequest request, NetRequest net)
        {
            if (net.Headers != null && net.Headers.Count > 0)
            {
                foreach (var h in net.Headers)
                {
                    if (h.Key.ToLower() == "accept")
                    {
                        request.Accept = h.Value;
                        continue;
                    }

                    request.Headers.Add(h.Key, h.Value);
                }
            }
        }

        public static NetResult Run(NetRequest net)
        {
            NetResult res = new NetResult()
            {
                Request = net
            };

            HttpWebResponse response = null;

            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(net.Url);

                if (net.TrustSsl)
                    System.Net.ServicePointManager.ServerCertificateValidationCallback =
                        ((sender, certificate, chain, sslPolicyErrors) => true);

                if (net.Method == null)
                    net.Method = System.Net.Http.HttpMethod.Post;

                request.Method = net.Method.ToString(); // HttpMethod.Post.ToString();

                request.UserAgent = "nethelper";

                request.AllowAutoRedirect = net.FollowRedirect;

                request.Accept = Constants.HttpContentType.ApplicationJson;

                request.ContentType = net.ContentType ?? Constants.HttpContentType.ApplicationFormUrlEncoded;

                AppendHeaders(request, net);

                if (net.Credentials != null)
                {
                    request.Credentials = new NetworkCredential(net.Credentials.Username, net.Credentials.Password);
                }

                if (net.Cookies != null)
                    request.CookieContainer = net.Cookies; //.Add(net.Cookies);

                if (net.Method != HttpMethod.Get)
                {
                    StreamWriter sw = new StreamWriter(request.GetRequestStream());

                    if (net.Data != null)
                    {

                        if (net.Data is string)
                            sw.Write(net.Data);
                        else 
                            sw.Write(JsonConvert.SerializeObject(net.Data));
                    }

                    sw.Close();
                }

                response = (HttpWebResponse)request.GetResponse();

                using (StreamReader sr =
                    new StreamReader(response.GetResponseStream()))
                {
                    res.Raw = sr.ReadToEnd();

                    res.Response = response;
                    res.StatusCode = response.StatusCode;

                    sr.Close();
                }
            }
            catch (WebException wex)
            {
                res.Status = wex.Status;

                response = wex.Response as HttpWebResponse;

                if (response != null)
                {
                    res.StatusCode = response.StatusCode;

                    res.Raw = new StreamReader(response.GetResponseStream()).ReadToEnd();
                }
                else
                    res.Raw = wex.Message;
            }
            catch (Exception ex)
            {
                //ContainerContext.Current.Logger.Error(ex, "");

                res.Status = WebExceptionStatus.UnknownError;

                res.Raw = ex.ToString();
            }

            try
            {
                if (response != null)
                    foreach (var k in response.Headers.AllKeys)
                        res.Headers.Add(k, response.Headers[k]);
            }
            catch(Exception e) {
                res.Headers.Add(Constants.HttpHeaders.ReadHeaderCrashed, e.Message);
            }

            res.Ended = DateTime.UtcNow;

            return res;
        }

        public static AuthenticationHeaderValue GetAuthorization(string username, string password)
        {
            return new AuthenticationHeaderValue(
                    "Basic", Convert.ToBase64String(
                        System.Text.ASCIIEncoding.ASCII.GetBytes(
                           $"{username}:{password}")));
        }

        //public static CookieContainer GetCookieContainer(HttpRequest SourceHttpRequest,
        //    HttpWebRequest TargetHttpWebRequest)
        //{
        //    System.Web.HttpCookieCollection sourceCookies = SourceHttpRequest.Cookies;
        //    if (sourceCookies.Count == 0)
        //        return null;
        //    else
        //    {
        //        CookieContainer cookieContainer = new CookieContainer();
        //        for (int i = 0; i < sourceCookies.Count; i++)
        //        {
        //            System.Web.HttpCookie cSource = sourceCookies[i];
        //            Cookie cookieTarget = new Cookie()
        //            {
        //                Domain = TargetHttpWebRequest.RequestUri.Host,
        //                Name = cSource.Name,
        //                Path = cSource.Path,
        //                Secure = cSource.Secure,
        //                Value = cSource.Value
        //            };
        //            cookieContainer.Add(cookieTarget);
        //        }
        //        return cookieContainer;
        //    }
        //}

        //public static CookieContainer GetCookieContainer(HttpRequest TargetHttpWebRequest)
        //{
        //    HttpCookieCollection sourceCookies = new HttpCookieCollection();

        //    if (sourceCookies.Count == 0)
        //        return null;
        //    else
        //    {
        //        CookieContainer cookieContainer = new CookieContainer();
        //        for (int i = 0; i < sourceCookies.Count; i++)
        //        {
        //            System.Web.HttpCookie cSource = sourceCookies[i];
        //            Cookie cookieTarget = new Cookie()
        //            {
        //                Domain = TargetHttpWebRequest.Url.Host,
        //                Name = cSource.Name,
        //                Path = cSource.Path,
        //                Secure = cSource.Secure,
        //                Value = cSource.Value
        //            };
        //            cookieContainer.Add(cookieTarget);
        //        }
        //        return cookieContainer;
        //    }
        //}

        public static async Task<NetResult> RunClientAsync(NetRequest net, HttpClient client)
        {
            NetResult res = new NetResult()
            {
                Request = net
            };

            var url = new Uri(net.Url);
            foreach (var h in net.Headers)
            {
                client.DefaultRequestHeaders.Add(h.Key, h.Value);
            }
            client.DefaultRequestHeaders.Add("User-Agent", "nethelper");
            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue(net.ContentType ?? Constants.HttpContentType.ApplicationJson));
            if (net.TrustSsl)
            {
                System.Net.ServicePointManager.ServerCertificateValidationCallback =
                   ((sender, certificate, chain, sslPolicyErrors) => true);
            }

            HttpResponseMessage response = null;
            if (net.Method == HttpMethod.Get)
            {
                response = await client.GetAsync(url);
            }
            else if (net.Method == HttpMethod.Post)
            {
                var json = JsonConvert.SerializeObject(net.Data);
                var data = new StringContent(json);
                response = await client.PostAsync(net.Url, data);

            };
            if (response.IsSuccessStatusCode)
            {
                res.StatusCode = response.StatusCode;
                res.Raw = await response.Content.ReadAsStringAsync();
            }
            else
            {
                res.Raw = response.Content.ReadAsStringAsync().Result;
                res.StatusCode = response.StatusCode;
            }

            res.Ended = DateTime.UtcNow;
            return res;
        }
    }

    public class NetPath
    {
        public static string Combine(params string[] values)
        {
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < values.Length; i++)
            {
                var s = values[i].Trim('/');

                if (i == values.Length - 1)
                    sb.Append("/" + s);
                else if (i == 0)
                    sb.Append(s);
                else
                    sb.Append("/" + s);
            }

            return sb.ToString();
        }
    }

    public class NetRequest
    {
        public string Url { get; set; }

        public string ContentType { get; set; } = Constants.HttpContentType.ApplicationJson;

        public object Data { get; set; }

        public bool FollowRedirect { get; set; } = false;

        public bool TrustSsl { get; set; } = true;

        public bool SetTlsVersion { get; set; } = true;

        public HttpMethod Method { get; set; } = HttpMethod.Get;

        public CookieContainer Cookies { get; set; }

        public Dictionary<string, string> Headers { get; set; }

        public NetCredentials Credentials { get; set; }
    }

    public class NetCredentials
    {
        public string Username { get; set; }

        public string Password { get; set; }
    }

    public class NetResult
    {
        public DateTime Started { get; set; } = DateTime.UtcNow;
        public DateTime Ended { get; set; }

        public NetRequest Request { get; set; }

        public string Raw { get; set; }

        public HttpWebResponse Response { get; set; }

        public HttpResponseMessage ResponseClient { get; set; }

        public HttpStatusCode StatusCode { get; set; }

        public WebExceptionStatus Status { get; set; }

        public Dictionary<string, string> Headers { get; set; } = new Dictionary<string, string>();
    }
}

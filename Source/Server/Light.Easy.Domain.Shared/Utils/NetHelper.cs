namespace Light.Easy.Domain.Shared.Utils
{
    using Light.Easy.Domain.Common;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Net;
    using System.Net.Http;
    using System.Text;

    public class NetHelper
    {
        public static NetResult Get(NetRequest net)
        {
            NetResult res = new NetResult()
            {
                Request = net
            };

            try
            {
                if (net.TrustSsl)
                    //Trust all certificates
                    ServicePointManager.ServerCertificateValidationCallback =
                        ((sender, certificate, chain, sslPolicyErrors) => true);

                if (net.SetTlsVersion)
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls13 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(net.Url);

                request.AllowAutoRedirect = net.FollowRedirect;

                AppendHeaders(request, net);

                if (net.Credentials != null)
                {
                    request.Credentials = new NetworkCredential(net.Credentials.Username, net.Credentials.Password);
                }

                HttpWebResponse response = (HttpWebResponse)request.GetResponse();

                using (StreamReader sr =
                    new StreamReader(response.GetResponseStream()))
                {
                    res.Raw = sr.ReadToEnd();

                    sr.Close();

                    res.StatusCode = response.StatusCode;

                    res.Response = response;

                }
            }
            catch (WebException wex)
            {
                res.Status = wex.Status;

                var response = wex.Response as HttpWebResponse;

                if(response != null)
                    res.StatusCode = response.StatusCode;

                if (wex.Response != null)
                    res.Raw = new StreamReader(wex.Response.GetResponseStream()).ReadToEnd();
                else
                    res.Raw = wex.ToString(); //todo : add something usefull 
            }
            catch (Exception ex)
            {
                res.Status = WebExceptionStatus.UnknownError;

                res.Raw = ex.ToString();
            }

            return res;
        }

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

        public static NetResult Post(NetRequest net)
        {
            NetResult res = new NetResult()
            {
                Request = net
            };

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

                StreamWriter sw = new StreamWriter(request.GetRequestStream());

                if (net.Data != null)
                {
                    sw.Write(net.Data);
                }

                sw.Close();

                HttpWebResponse response = (HttpWebResponse)request.GetResponse();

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

                var response = wex.Response as HttpWebResponse;

                res.StatusCode = response.StatusCode;

                res.Raw = new StreamReader(wex.Response.GetResponseStream()).ReadToEnd();
            }
            catch (Exception ex)
            {
                res.Status = WebExceptionStatus.UnknownError;

                res.Raw = ex.ToString();
            }

            return res;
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
    }

    public class NetPath
    {
        public static string Combine(params string[] values) {
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < values.Length; i++)
            {
                var s = values[i].Trim('/');

                if (i == values.Length - 1)
                    sb.Append("/" + values[i]);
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

        public string ContentType { get; set; } = "application/json; charset=UTF-8";

        public string Data { get; set; }

        public bool FollowRedirect { get; set; } = false;

        public bool TrustSsl { get; set; } = true;

        public bool SetTlsVersion { get; set; } = true;

        public HttpMethod Method { get; set; }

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
        public NetRequest Request { get; set; }

        public string Raw { get; set; }

        public HttpWebResponse Response { get; set; }

        public HttpStatusCode StatusCode { get; set; }

        public WebExceptionStatus Status { get; set; }
    }
}

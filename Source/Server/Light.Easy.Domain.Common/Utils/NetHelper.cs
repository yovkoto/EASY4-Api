namespace Light.Easy.Domain.Common.Utils
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Shared.Error;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Text;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Common.Log;
    using Light.Easy.Domain.Shared.Error;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    public static class NetHelper
    {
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

                ServicePointManager.ServerCertificateValidationCallback =
                    (sender, certificate, chain, sslPolicyErrors) =>
                    {
                        if (sslPolicyErrors == System.Net.Security.SslPolicyErrors.None)
                        {
                            return true;
                        }
                        else if (sslPolicyErrors.HasFlag(System.Net.Security.SslPolicyErrors.RemoteCertificateNameMismatch))
                        {
                            if (sender is HttpWebRequest req)
                            {
                                if (req.RequestUri.DnsSafeHost.StartsWith("83.169.48.")
                                || req.RequestUri.DnsSafeHost.Contains("tradelight.net")
                                || req.RequestUri.DnsSafeHost.Contains("vf-easy.de"))
                                {
                                    return true;
                                }
                            }
                        }

                        return false;
                    };

                if (net.Method == null)
                {
                    net.Method = HttpMethod.Post;
                }

                request.Method = net.Method.ToString(); // HttpMethod.Post.ToString();

                request.UserAgent = "nethelper";

                request.AllowAutoRedirect = net.FollowRedirect;

                request.Accept = HttpContentType.ApplicationJson;

                request.ContentType = net.ContentType ?? HttpContentType.ApplicationFormUrlEncoded;

                AppendHeaders(request, net);

                if (net.Credentials != null)
                {
                    request.Credentials = new NetworkCredential(net.Credentials.Username, net.Credentials.Password);

                    // request.Headers.Add(Constants.Security.Authorization, string.Format("Basic {0}", net.Credentials.GetBasic()));
                }

                if (net.Cookies != null)
                {
                    request.CookieContainer = net.Cookies; // .Add(net.Cookies);
                }

                if (net.Method != HttpMethod.Get)
                {
                    StreamWriter sw = new StreamWriter(request.GetRequestStream());

                    if (net.Data != null)
                    {
                        if (net.Data is string)
                        {
                            sw.Write(net.Data);

                            // 2023-04-27 sm -> fix not needed kills umlauts
                            // request.ContentLength = net.Data.ToString().Length;
                        }
                        else
                        {
                            var d = JsonConvert.SerializeObject(net.Data);

                            sw.Write(d);

                            // 2023-04-26 sm -> fix not needed kills umlauts
                            // request.ContentLength = d.Length;
                        }
                    }

                    sw.Close();
                }

                response = (HttpWebResponse)request.GetResponse();

                //----------------------
                if (response.ContentType == HttpContentType.ApplicationPdfUTF)
                {
                    using (Stream responseStream = response.GetResponseStream())
                    {
                        // Read the response content as a byte array
                        using (MemoryStream memoryStream = new MemoryStream())
                        {
                            responseStream.CopyTo(memoryStream);
                            byte[] pdfData = memoryStream.ToArray();

                            res.ResponseAsBytes = pdfData;
                            res.Raw = JsonConvert.SerializeObject(new { });
                            res.StatusCode = response.StatusCode;
                            res.Response = response;
                        }
                    }
                }
                else
                {
                    using (StreamReader sr =
                                  new StreamReader(response.GetResponseStream()))
                    {
                        res.Raw = sr.ReadToEnd();

                        res.Response = response;
                        res.StatusCode = response.StatusCode;

                        sr.Close();
                    }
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
                {
                    res.Raw = wex.Message;
                }
            }
            catch (Exception ex)
            {
                // ContainerContext.Current.Logger.Error(ex, "");
                res.Status = WebExceptionStatus.UnknownError;

                res.Raw = ex.ToString();
            }

            try
            {
                if (response != null)
                {
                    foreach (var k in response.Headers.AllKeys)
                    {
                        res.Headers.Add(k, response.Headers[k]);
                    }
                }
            }
            catch (Exception e)
            {
                res.Headers.Add(Constants.HttpHeaders.ReadHeaderCrashed, e.Message);
            }

            res.Ended = DateTime.UtcNow;

            return res;
        }

        public static AuthenticationHeaderValue GetAuthorization(string username, string password)
        {
            return new AuthenticationHeaderValue(
                    "Basic", Convert.ToBase64String(
                        Encoding.ASCII.GetBytes(
                           $"{username}:{password}")));
        }

        public static async Task<NetResult> RunClientAsync(NetRequest net, HttpClient client)
        {
            NetResult res = new NetResult()
            {
                Request = net
            };

            var url = new Uri(net.Url);

            foreach (var h in net.Headers)
            {
                if (client.DefaultRequestHeaders.Contains(h.Key))
                {
                    client.DefaultRequestHeaders.Remove(h.Key);
                }

                client.DefaultRequestHeaders.TryAddWithoutValidation(h.Key, h.Value);
            }

            client.DefaultRequestHeaders.Add("User-Agent", "nethelper");

            // client.DefaultRequestHeaders.Add("x-correlation-id")
            client.DefaultRequestHeaders.Add("AllowAutoRedirect", net.FollowRedirect.ToString());
            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue(HttpContentType.ApplicationJson));

            HttpResponseMessage response = null;
            if (net.Method == HttpMethod.Get)
            {
                response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
            }
            else
            {
                HttpContent content = null;
                if (net.ContentType == null || net.ContentType == HttpContentType.ApplicationJson)
                {
                    var json = JsonConvert.SerializeObject(net.Data, net.SerializerSettings);
                    content = new StringContent(json, Encoding.UTF8, HttpContentType.ApplicationJson);
                }

                // for body can be raw, form-urlended, binary, form-data
                if (net.ContentType == HttpContentType.ApplicationFormUrlEncoded)
                {
                    var keyValues = net.Data.ToString()
                    .Split('&')
                    .Select(p => p.Split('='))
                    .ToDictionary(p => p[0], p => p.Length > 1 ? Uri.UnescapeDataString(p[1]) : null);

                    content = new FormUrlEncodedContent(keyValues);
                }

                response = await client.PostAsync(url, content); // .ConfigureAwait(false);
            }

            if (response.IsSuccessStatusCode)
            {
                res.StatusCode = response.StatusCode;

                if (net.ReturnStream)
                {
                    res.Stream = await response.Content.ReadAsStreamAsync();
                }
                else
                {
                    res.Raw = await response.Content.ReadAsStringAsync();
                }
            }
            else
            {
                res.Raw = response.Content.ReadAsStringAsync().Result;
                res.StatusCode = response.StatusCode;
            }

            res.ResponseClient = response;
            res.Ended = DateTime.UtcNow;
            return res;
        }

        private static void AppendHeaders(HttpWebRequest request, NetRequest net)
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
    }

    public class NetPath
    {
        public static string Combine(params string[] values)
        {
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < values.Length; i++)
            {
                // 2024-09-26 sm: nba failed.
                if (string.IsNullOrEmpty(values[i]))
                {
                    continue;
                }

                var s = values[i].Trim('/');

                if (i == values.Length - 1)
                {
                    sb.Append("/" + s);
                }
                else if (i == 0)
                {
                    sb.Append(s);
                }
                else
                {
                    sb.Append("/" + s);
                }
            }

            return sb.ToString();
        }
    }

    public class NetRequest
    {
        public string Url { get; set; }

        public string ContentType { get; set; } = HttpContentType.ApplicationJson;

        public object Data { get; set; }

        public bool FollowRedirect { get; set; } = false;

        public bool SetTlsVersion { get; set; } = true;

        public HttpMethod Method { get; set; } = HttpMethod.Get;

        public CookieContainer Cookies { get; set; }

        public Dictionary<string, string> Headers { get; set; }

        public NetCredentials Credentials { get; set; }

        public LogContextBase LogContext { get; set; }

        public bool ReturnStream { get; set; }

        public JsonSerializerSettings SerializerSettings { get; set; }

        public bool HasContent
        {
            get
            {
                return this.Data != null;
            }
        }

        public string GetHeaders()
        {
            if (this.Headers == null)
            {
                return null;
            }

            return string.Join(Defaults.DefaultListSeparator, this.Headers.Select(x => $"{x.Key}={x.Value}").ToList());
        }

        public string SerializeData()
        {
            return this.Data == null ? string.Empty : JsonHelper.Serialize(this.Data, JsonHelper.LogReduced);
        }
    }

    public class NetCredentials
    {
        public NetCredentials()
        {
        }

        public NetCredentials(string usernamr, string password)
        {
            this.Username = usernamr;

            this.Password = password;
        }

        public string Username { get; set; }

        public string Password { get; set; }

        public string Token { get; set; }

        public string GetBasic()
        {
            string encoded = Convert.ToBase64String(Encoding.GetEncoding("ISO-8859-1")
                                           .GetBytes(this.Username + ":" + this.Password));

            return encoded;
        }
    }

    public class NetResult
    {
        public DateTime Started { get; set; } = DateTime.UtcNow;

        public DateTime Ended { get; set; }

        public NetRequest? Request { get; set; }

        public string? Raw { get; set; }

        public byte[] ResponseAsBytes { get; set; }

        public HttpWebResponse Response { get; set; }

        public HttpResponseMessage ResponseClient { get; set; }

        public HttpStatusCode StatusCode { get; set; }

        public WebExceptionStatus Status { get; set; }

        public bool IsSuccessStatusCode
        {
            get
            {
                return (int)this.StatusCode >= 200 && (int)this.StatusCode < 300;
            }
        }

        public Dictionary<string, string> Headers { get; set; } = new Dictionary<string, string>();

        public Stream Stream { get; internal set; }

        public T CastRaw<T>() => JsonConvert.DeserializeObject<T>(this.Raw);

        /// <summary>
        /// Will check the statusCode of current request.
        /// </summary>
        /// <param name="throwable">If true an exception will be thrown.</param>
        /// <returns>True on success.</returns>
        /// <exception cref="EasyException"><see cref="EasyException"/>.</exception>
        public bool EnsureSuccessStatusThrowable(bool throwable = false)
        {
            if ((int)this.StatusCode < 200 || (int)this.StatusCode > 300)
            {
                if (throwable)
                {
                    throw new EasyException(string.Format(ErrorCodes.App.InvalidApiResponse, (int)this.StatusCode));
                }
                else
                {
                    return false;
                }
            }

            return true;
        }

        public void Assign(object response)
        {
            if (response.GetType() == typeof(HttpResponseMessage))
            {
                this.ResponseClient = (HttpResponseMessage)response;
            }
            else if (response.GetType() == typeof(HttpWebResponse))
            {
                this.Response = (HttpWebResponse)response;
            }
            else
            {
                throw new EasyException(ErrorCodes.App.UnsupportedType);
            }
        }
    }
}

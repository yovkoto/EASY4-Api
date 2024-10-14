namespace TestData
{
    using Light.Easy.Domain.Common.Utils;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Extensions;
    using System.Runtime.CompilerServices;
    using Light.Easy.Domain.Common.Models;
    using Newtonsoft.Json;
    using Amazon.Runtime.Internal.Endpoints.StandardLibrary;
    using Light.Easy.Domain.Common;

    public static class MockObject
    {
        private static string raw;

        private static Dictionary<string, string> Cache = new Dictionary<string, string>();

        public static T Get<TParent, T>(string name)
        {
            var attr = AttributeHelper.GetAttribute<TParent, MockAttribute>();

            string url = string.Empty;

            if (attr != null)
            {
                url = NetPath.Combine(Library.BaseUrl, attr.Address, name).ToLower();
            }

            string s = string.Empty;

            if (Cache.ContainsKey(url))
            {
                s = Cache[url];
            }
            else
            {
                s = MockObject.Load(url);
            }

            return JsonConvert.DeserializeObject<T>(s);
        }

        public static TParent Get<TParent>()
            where TParent : class, new()
        {
            var attr = AttributeHelper.GetAttribute<TParent, MockAttribute>();

            if (attr != null)
            {
                if (attr.IsContainer)
                {
                    return new TParent();
                }
            }

            return null;
        }

        private static string Load(string url)
        {
            var res = NetHelper.Run(new NetRequest()
            {
                Method = System.Net.Http.HttpMethod.Get,
                Url = url,
                Headers = new Dictionary<string, string>()
                {
                    { Constants.HttpHeaders.Authorization, "Basic TWlsZUtpdGljOk1pbGlvbmktS2FtaW9uaSEyMDI0" }
                }
            });

            if (res.StatusCode == System.Net.HttpStatusCode.OK)
            {
                Cache.Add(url, res.Raw);
            }

            return res.Raw;
        }
    }
}

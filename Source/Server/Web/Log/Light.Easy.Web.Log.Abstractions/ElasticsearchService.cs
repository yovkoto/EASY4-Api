namespace Light.Easy.Web.Log.Abstractions
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Http;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Web.Log.Domain.ElasticSearch;
    using static Light.Easy.Domain.Common.Constants;

    public class ElasticsearchService : IElasticsearch
    {
        //this will be the query for time
        private readonly string query = $@"
            {{
                ""query"": {{
                    ""range"": {{
                        ""@timestamp"": {{
                            ""gte"": ""2022"",
                            ""lte"": ""2023""
                        }}
                    }}
                }}
            }}";

        private readonly string specificProcessId = $@"
            {{
                ""query"": {{
                ""match"": {{
                    ""RenderedMessageJson.Response.process_id"": ""cfa6fd64-3dd5-11ee-a277-026bc0e178df""
                }}
                }}
            }}
        ";

        public async Task<string> GetKibanaData(string indexName, string size)
        {
            EasyContainer logBase = ContainerContext.Current.Configuration.Global.Containers.Where(connection => connection.Key == Containers.Log).First();
            NetResult res = NetHelper.Run(new NetRequest()
            {
                Url = NetPath.Combine(logBase.Url, $"/{indexName}/_search?size={size}"),
                Method = HttpMethod.Post,
                Data = this.query,
                ContentType = "application/json",
                Headers = new Dictionary<string, string>()
                {
                    { Security.Authorization, "Basic ZWxhc3RpYzohIUFzMjM0NTY=" }
                }
            });

            if (res.StatusCode == System.Net.HttpStatusCode.OK)
                return res.Raw;
            else
                throw new EasyException(ErrorCodes.Internal.ApiError);
        }
    }
}

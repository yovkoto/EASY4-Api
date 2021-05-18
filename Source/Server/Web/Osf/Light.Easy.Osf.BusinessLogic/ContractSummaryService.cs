namespace Light.Easy.Osf.BusinessLogic
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Selections;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.ContractSummaryModels;
    using Light.Easy.Osf.Domain.DocumentModels;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;

    internal class ContractSummaryService : IContractSummaryService
    {
        private readonly IOrderService orderService;
        private readonly IJsonDataService jsonDataService;

        public ContractSummaryService(IOrderService orderService, IJsonDataService jsonDataService)
        {
            this.orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
            this.jsonDataService = jsonDataService ?? throw new ArgumentNullException(nameof(jsonDataService));
        }

        public cs Prepare(ProcessDTO process)
        {
            var cs = new cs()
            {
                ContractSummaryId = process.Id.ToString()
            };

            return cs;
        }

        public async Task<object> PrepareForParty(Tree selection)
        {
            var basketResponse = NetHelper.Run(new NetRequest()
            {
                Method = HttpMethod.Post,
                Url = "http://localhost:5001/product/basket",
                Headers = new Dictionary<string, string>
                {
                    {"Authorization","Bearer eyJhbGciOiJodHRwOi8vd3d3LnczLm9yZy8yMDAxLzA0L3htbGRzaWctbW9yZSNobWFjLXNoYTI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1lIjoic3lzIiwiaHR0cDovL3NjaGVtYXMub3RlbG8uZGUvY2xhaW1zL3Byb2ZpbGUvdm8vcmV0YWlsZXJOYW1lIjoibGlnaHRkcyIsImh0dHA6Ly9zY2hlbWFzLm90ZWxvLmRlL2NsYWltcy9wcm9maWxlL3ZvL3ZvaWQiOiI5OTk5OTk5OSIsImh0dHA6Ly9zY2hlbWFzLm90ZWxvLmRlL2NsYWltcy9wcm9maWxlL3ZvL3Zwa24iOiI5OTk5OTk5OSIsImh0dHA6Ly9zY2hlbWFzLm90ZWxvLmRlL2NsYWltcy9wcm9maWxlL3ZvL2Zudm9pZCI6Ijk5OTk5OTk5IiwiaHR0cDovL3NjaGVtYXMubWljcm9zb2Z0LmNvbS93cy8yMDA4LzA2L2lkZW50aXR5L2NsYWltcy9yb2xlIjoiUG9ydGFsQWRtaW5pc3RyYXRvciJ9.sY6ioMuD6DolvtS7HJubtTcSYLY-odPlUT6tW2fQo0s"}
                },
                Data = selection
            });

            SelectionsTree selectionsTree;
            List<List<(string OsfKey, string Id)>> osfKeys;
            if (basketResponse.StatusCode == HttpStatusCode.OK)
            {
                var deserialized = JsonConvert.DeserializeObject<IEnumerable<ProductDTO>>(basketResponse.Raw);

                osfKeys = deserialized
                    .Select(x => x.Hardware
                        .Select(h => (
                            h.OsfKey,
                            h.Id
                        ))
                        .Concat(x.Options
                            .Select(h => (
                            h.OsfKey,
                            h.Id
                        )))
                        .Append((
                            x.OsfKey,
                            x.Id
                        )).ToList())
                        .ToList();

                selectionsTree = JsonConvert.DeserializeObject<SelectionsTree>("{\"Selections\": " + JsonConvert.SerializeObject(selection) + "}");

                // UpdateSelection(selectionsTree, osfKeys);
                // var updateSelection = this.orderService.UpdateOrder(selection);

                var t1 = selectionsTree.Selections.OrderBFS().ToList();
                var t2 = selectionsTree.Selections.OrderDFS().ToList();

                List<object> wwwww = new List<object>();
                foreach (var keys in osfKeys)
                {
                    foreach (var x in keys)
                    {
                        var obj = await this.jsonDataService.GetProduct(x.OsfKey);

                        wwwww.Add(obj);
                    }
                }
            }



            var res = NetHelper.Run(new NetRequest()
            {
                Method = HttpMethod.Get,
                Url = "http://localhost:5001/osf/propertymap",
                Headers = new Dictionary<string, string>
                {
                    {"Authorization","Bearer eyJhbGciOiJodHRwOi8vd3d3LnczLm9yZy8yMDAxLzA0L3htbGRzaWctbW9yZSNobWFjLXNoYTI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1lIjoic3lzIiwiaHR0cDovL3NjaGVtYXMub3RlbG8uZGUvY2xhaW1zL3Byb2ZpbGUvdm8vcmV0YWlsZXJOYW1lIjoibGlnaHRkcyIsImh0dHA6Ly9zY2hlbWFzLm90ZWxvLmRlL2NsYWltcy9wcm9maWxlL3ZvL3ZvaWQiOiI5OTk5OTk5OSIsImh0dHA6Ly9zY2hlbWFzLm90ZWxvLmRlL2NsYWltcy9wcm9maWxlL3ZvL3Zwa24iOiI5OTk5OTk5OSIsImh0dHA6Ly9zY2hlbWFzLm90ZWxvLmRlL2NsYWltcy9wcm9maWxlL3ZvL2Zudm9pZCI6Ijk5OTk5OTk5IiwiaHR0cDovL3NjaGVtYXMubWljcm9zb2Z0LmNvbS93cy8yMDA4LzA2L2lkZW50aXR5L2NsYWltcy9yb2xlIjoiUG9ydGFsQWRtaW5pc3RyYXRvciJ9.sY6ioMuD6DolvtS7HJubtTcSYLY-odPlUT6tW2fQo0s"}
                },
            });

            OsfPropertyMapModel[] propertyMap;
            if (res.StatusCode == HttpStatusCode.OK)
            {
                propertyMap = JsonConvert.DeserializeObject<OsfPropertyMapModel[]>(res.Raw);
                // return default;
            }



            return default;

            void UpdateSelection(SelectionsTree selections, IEnumerable<(string OsfKey, string Id)> data)
            {
                DFS(selections.Selections);

                void DFS(TreeK<Selection> node)
                {
                    foreach (var child in node.children)
                    {
                        DFS(child);
                    }

                    if (node.value.id != "root")
                    {
                        node.value.id = data.FirstOrDefault(x => x.Id.Contains(node.value.id)).OsfKey;
                    }
                }
            }
        }

        public class ContractSummaryResult
        {
            public cs cs { get; set; }

            public List<string> DebugInformation { get; set; } = new List<string>();
        }
    }
}
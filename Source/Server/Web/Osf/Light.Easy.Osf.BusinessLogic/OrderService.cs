namespace Light.Easy.Osf.BusinessLogic
{
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Selections;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Models.DTO.Booking;
    using AutoMapper;
    using Light.Easy.Domain.Abstractions;
    using Newtonsoft.Json;

    internal class OrderService : IOrderService
    {
        private readonly IPCatService dataService;
        private readonly ILigService ligService;
        private readonly IMapper mapper;
        private readonly ICache cache;

        public OrderService(IPCatService dataService, ILigService ligService, IMapper mapper, ICache cache)
        {
            this.dataService = dataService;
            this.ligService = ligService;
            this.mapper = mapper;
            this.cache = cache;
        }

        public async Task<bool> MakeOrder(OperationContext context)
        {
            context.Model = JsonConvert.DeserializeObject<OrderDTO>(context.Model.ToString());

            var orderModel = context.Model as OrderDTO;
            orderModel = await this.UpdateOrder(orderModel); // We load prices and names

            var cs = this.mapper.Map<OrderDTO, Domain.DocumentModels.cs>(orderModel); // map to lig document request model

            string contractId = (await this.ligService.SendDocumentCable(cs)).ContractId; // TODO SUPPORT ALL TYPES NOT ONLY CABLE HERE

            // save to cache so we can get it when we recieve the document in document-callback from LIG
            await this.cache.SetObjectAsync(contractId, orderModel);

            return true;
        }

        public async Task<OrderDTO> UpdateOrder(OrderDTO order)
        {
            var rawData = await this.GetRawData(order.Selections);

            var priceByperiod = GeneratePrices(rawData);

            UpdateDFS(order.Selections, rawData);

            order.TotalPrices = priceByperiod.TotalPrices;

            return order;
        }

        private async Task<IList<SelectionRawData>> GetRawData(TreeK<Selection> selections)
        {
            var result = new List<SelectionRawData>();

            var data = await this.dataService.GetAllProducts();

            DFS(selections);

            return result;

            void DFS(TreeK<Selection> node)
            {
                foreach (TreeK<Selection> child in node.children)
                {
                    DFS(child);
                }

                if (node.value.Id != "root")
                {
                    var model = data
                   .Where(x => x.Sku.Contains(node.value.Id))
                   .Select(x => new SelectionRawData
                   {
                       id = x.Sku,
                       maf = x.Maf,
                       price = x.Price,
                       packageSubtypeId = x.PackageSubtypeId,
                       minimumContractDuration = x.MinimumContractDuration,
                       description = x.Name,
                       displayNameCart = x.DisplayNameCart,
                   })
                   .FirstOrDefault();

                    result.Add(model);
                }
            }
        }

        private SelectionPrice GeneratePrices(IEnumerable<SelectionRawData> data)
        {
            var total = new SelectionPrice();

            var totalPerMonth = new Dictionary<int, decimal>();

            foreach (var orderValue in data.OrderBy(x => x.minimumContractDuration))
            {
                if (orderValue.minimumContractDuration == 0 && orderValue.price != 0)
                {
                    total.SinglePrice += orderValue.price.Value;

                    continue;
                }

                foreach (var i in totalPerMonth)
                {
                    totalPerMonth[i.Key] += orderValue.maf;
                }

                _ = totalPerMonth.TryAdd(orderValue.minimumContractDuration, orderValue.maf);
            }

            var list = totalPerMonth.Select(x => new { x.Key, x.Value }).ToList();

            var index = 0;

            var range = new List<(int Month, decimal Price)>();

            for (int i = 0; i < list.Max(x => x.Key); i++)
            {
                range.Add((i + 1, list[index].Value));
                var month = list[index].Key;

                if (i == month)
                {
                    index++;
                }
            }

            total.TotalPrices = range.GroupBy(
                 x => x.Price,
                 x => x.Month,
                 (price, months) => new PricePerMonth
                 {
                     Price = price,
                     Start = months.Min(),
                     End = months.Max()
                 })
                 .ToList();

            return total;
        }

        private void UpdateDFS(TreeK<Selection> selections, IList<SelectionRawData> rawData)
        {
            var tempData = this.GetTempData(rawData);

            DFS(selections);

            void DFS(TreeK<Selection> node)
            {
                foreach (var child in node.children)
                {
                    DFS(child);
                }

                if (node.value.Id != "root" && rawData.Any(x => x.id.Contains(node.value.Id)))
                {
                    node.value.Id = rawData.FirstOrDefault(x => x.id.Contains(node.value.Id)).id;
                    node.value.Price = tempData[node.value.Id];

                    var modelWithUpdatedProps = rawData.FirstOrDefault(x => x.id.Contains(node.value.Id));

                    node.value.Type = modelWithUpdatedProps.packageSubtypeId;
                    node.value.Name = modelWithUpdatedProps.displayNameCart;
                }
            }
        }

        private IDictionary<string, SelectionPrice> GetTempData(IList<SelectionRawData> rawData)
        {
            var temp = new Dictionary<string, List<(int Month, decimal Maf, decimal SinglePirce)>>();

            for (int i = 0; i < rawData.Count; i++)
            {
                var list = rawData[i];

                temp.Add(list.id, new List<(int Month, decimal Maf, decimal SinglePirce)>());

                if (list.price != 0)
                {
                    temp[list.id].Add((default, default, list.price.Value));
                }


                for (int j = 0; j < list.minimumContractDuration + 1; j++)
                {
                    temp[list.id].Add((j + 1, list.maf, default));
                    if (j == 23)
                    {
                        break;
                    }
                }
            }

            var tempData = temp
                .ToDictionary(
                    k => k.Key,
                    v => v.Value.GroupBy(
                        y => (Maf: y.Maf, Price: y.SinglePirce),
                        y => y.Month,
                        (prices, months) => (prices.Price != 0) switch
                            {
                                true => new SelectionPrice
                                {
                                    SinglePrice = prices.Price,
                                },
                                _ => new SelectionPrice
                                {
                                    PricePerMonth = new PricePerMonth
                                    {
                                        Price = prices.Maf,
                                        Start = months.Min(),
                                        End = months.Max()
                                    }
                                }
                            })
                        .First());

            return tempData;
        }
    }
}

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
        private readonly IJsonDataService dataService;
        private readonly ILigService ligService;
        private readonly IMapper mapper;
        private readonly ICache cache;

        public OrderService(IJsonDataService dataService, ILigService ligService, IMapper mapper, ICache cache)
        {
            this.dataService = dataService;
            this.ligService = ligService;
            this.mapper = mapper;
            this.cache = cache;
        }

        public async Task<bool> MakeOrder(OperationContext context)
        {
            context.model = JsonConvert.DeserializeObject<OrderDTO>(context.model.ToString());

            var orderModel = context.model as OrderDTO;
            orderModel = await this.UpdateOrder(orderModel); // We load prices and names

            var cs = this.mapper.Map<OrderDTO, Domain.DocumentModels.cs>(orderModel); // map to lig document request model

            string contractId = await this.ligService.SendDocumentCable(cs); // TODO SUPPORT ALL TYPES NOT ONLY CABLE HERE

            // save to cache so we can get it when we recieve the document in document-callback from LIG
            await this.cache.SetObjectAsync(contractId, orderModel);

            return true;
        }

        public async Task<OrderDTO> UpdateOrder(OrderDTO order)
        {
            var rawData = await this.GetRawData(order.selections);

            var repeatebleRawData = rawData
                .Where(x => x.priceRepeated != default)
                .ToList();

            var fixedRawData = rawData
                .Where(x => x.priceRepeated == default)
                .ToList();

            var repeatebleData =
                this.MapRepeatebleData(repeatebleRawData);

            var fixexData =
                this.MapFixedData(fixedRawData);

            var concatData = repeatebleData
                .Concat(fixexData)
                .ToDictionary(k => k.Key, v => v.Value);

            var totalData = this.GetTotalData(concatData);

            this.UpdateDFS(order.selections, concatData, rawData);

            order.totalPrices = totalData;

            return order;
        }

        private PriceInfoType GetTotalData(IDictionary<string, RawPriceInfoType> data)
        {
            var prices = new RawPriceInfoType();

            var rawTotalSliding = new List<RawSlidingPriceType>();

            foreach (var item in data.Values)
            {
                rawTotalSliding.AddRange(item.SlidingPrice);
            }

            var output = new PriceInfoType();

            if (rawTotalSliding.Count == 0)
            {
                return output;
            }

            var updateSlidingPrices = rawTotalSliding
                .Where(x => x.EndMonth == Month.notSet && x.StartingMonth == Month.notSet)
                .Sum(x => x.MonthlyPriceIncTax);

            rawTotalSliding = rawTotalSliding
                .Where(x => x.StartingMonth != Month.notSet)
                .OrderBy(x => x.EndMonth)
                .ThenBy(x => x.StartingMonth)
                .ToList();

            var count = rawTotalSliding.Where(x => x.EndMonth != Month.notSet).Count();
            var sortedRawSlidingWithEndMonth = rawTotalSliding
                .GetRange(0, count)
                .OrderBy(x => x.EndMonth);

            rawTotalSliding
                .RemoveRange(0, count);

            rawTotalSliding = sortedRawSlidingWithEndMonth.Concat(rawTotalSliding).ToList();

            prices.OneTimeTotalIncTax = data.Sum(x => x.Value.OneTimeTotalIncTax);

            prices.SlidingPrice.Add(rawTotalSliding.First());

            for (var i = 0; i < rawTotalSliding.Count; i++)
            {
                RawSlidingPriceType value;

                if (i == rawTotalSliding.Count - 1)
                {
                    value = rawTotalSliding[i];
                }
                else
                {
                    value = rawTotalSliding[i + 1];
                }

                RawSlidingPriceType priceType = new RawSlidingPriceType();

                var valueSliding = prices.SlidingPrice
                    .FirstOrDefault(x => x.StartingMonth == value.StartingMonth);

                var matches = prices.SlidingPrice
                    .Where(x => x.StartingMonth >= value.StartingMonth || x.StartingMonth <= value.EndMonth)
                    .ToList();

                if (matches.Count != 0)
                {
                    // maybe in future we have bug in constraints in this loop
                    for (var j = 0; j < matches.Count; j++)
                    {
                        var item = matches[j];

                        priceType = null;

                        if (item.StartingMonth >= value.StartingMonth)
                        {
                            item.MonthlyPriceIncTax += value.MonthlyPriceIncTax;
                        }

                        if (item.EndMonth < value.EndMonth && item.EndMonth >= value.StartingMonth) // <= maybe HERE
                        {
                            value.StartingMonth = (item.EndMonth + 1);
                            priceType = value;
                        }
                        else if (item.EndMonth < value.EndMonth
                            && item.EndMonth < value.StartingMonth
                            && !prices.SlidingPrice.Any(x => x.EndMonth == value.StartingMonth || x.StartingMonth == value.StartingMonth)) // <= maybe HERE
                        {
                            priceType = new RawSlidingPriceType
                            {
                                EndMonth = value.EndMonth,
                                StartingMonth = value.StartingMonth,
                                MonthlyPriceIncTax = value.MonthlyPriceIncTax
                            };

                            prices.SlidingPrice.Add(priceType); // <= maybe HERE

                            continue;
                        }

                        if (priceType != null && j == matches.Count - 1) // <= maybe HERE
                        {
                            prices.SlidingPrice.Add(priceType);

                            matches = prices.SlidingPrice
                                .Where(x => x.StartingMonth >= value.StartingMonth || x.StartingMonth <= value.EndMonth)
                                .ToList();

                            break; // <= maybe HERE
                        }
                    }
                }
            }

            foreach (var item in prices.SlidingPrice)
            {
                item.MonthlyPriceIncTax += updateSlidingPrices;
            }

            output = new PriceInfoType
            {
                OneTimeTotalIncTax = prices.OneTimeTotalIncTax,
                OneTimeTotalNoTax = prices.OneTimeTotalNoTax,
                OneTimeTotalNoTaxSpecified = prices.OneTimeTotalNoTaxSpecified,
                SlidingPrice = this.MapToSlidingPrice(prices.SlidingPrice)
            };

            return output;
        }

        private void UpdateDFS(Tree<Selection> selections, IDictionary<string, RawPriceInfoType> data, IList<SelectionRawData> rawData)
        {
            Dictionary<string, PriceInfoType> tempData = new Dictionary<string, PriceInfoType>();
            foreach (var key in data.Keys)
            {
                var value = new PriceInfoType
                {
                    OneTimeTotalIncTax = data[key].OneTimeTotalIncTax,
                    OneTimeTotalNoTax = data[key].OneTimeTotalNoTax,
                    OneTimeTotalNoTaxSpecified = data[key].OneTimeTotalNoTaxSpecified,
                    SlidingPrice = this.MapToSlidingPrice(data[key].SlidingPrice)
                };

                tempData.Add(key, value);
            }

            DFS(selections);

            void DFS(Tree<Selection> node)
            {
                foreach (Tree<Selection> child in node.children)
                {
                    DFS(child);
                }

                if (node.value.id != "root" && tempData.ContainsKey(node.value.id))
                {
                    node.value.prices = tempData[node.value.id];

                    var modelWithUpdatedProps = rawData.FirstOrDefault(x => x.id == node.value.id);

                    node.value.type = modelWithUpdatedProps.packageSubtypeId;
                    node.value.name = modelWithUpdatedProps.displayNameCart;
                }
            }
        }

        private IDictionary<string, RawPriceInfoType> MapFixedData(IEnumerable<SelectionRawData> data)
        {
            var fixedPriceByProduct = new Dictionary<string, RawPriceInfoType>();

            foreach (var orderValue in data)
            {
                var priceInfoType = new RawPriceInfoType
                {
                    OneTimeTotalIncTax = orderValue.price.HasValue ? (decimal)orderValue.price.Value : 0
                };

                fixedPriceByProduct.Add(orderValue.id, priceInfoType);
            }

            return fixedPriceByProduct;
        }

        private IDictionary<string, RawPriceInfoType> MapRepeatebleData(IEnumerable<SelectionRawData> data)
        {
            var slidingPriceByProduct = new Dictionary<string, List<RawSlidingPriceType>>();

            foreach (var orderValue in data.OrderBy(x => x.priceSliding))
            {
                slidingPriceByProduct.Add(orderValue.id, new List<RawSlidingPriceType>());

                RawSlidingPriceType slidingPriceType;

                if (orderValue.priceSliding == null)
                {
                    var price = decimal.Parse(orderValue.priceRepeated.Replace(',', '.'));
                    slidingPriceType = new RawSlidingPriceType
                    {
                        MonthlyPriceIncTax = price
                    };

                    AddValue(slidingPriceByProduct[orderValue.id], slidingPriceType);

                    continue;
                }

                var sliding = orderValue.priceSliding
                    .Split(':')
                    .Select(x => x == string.Empty ? Month.notSet : Enum.Parse<Month>(x))
                    .ToList();

                var pricing = orderValue.priceRepeated
                     .Split(':', StringSplitOptions.RemoveEmptyEntries)
                     .Select(x => x.Replace(',', '.'))
                     .Select(x => decimal.Parse(x))
                     .ToList();


                for (var i = 0; i < sliding.Count; i++)
                {
                    var startingMonth = Month.one;

                    slidingPriceType = new RawSlidingPriceType
                    {
                        StartingMonth = startingMonth,
                        MonthlyPriceIncTax = pricing[i]
                    };

                    if (slidingPriceByProduct[orderValue.id].Count == 0)
                    {
                        slidingPriceType.EndMonth = sliding[i];

                        AddValue(slidingPriceByProduct[orderValue.id], slidingPriceType);

                        continue;
                    }

                    startingMonth = (sliding[i - 1] + 1);
                    slidingPriceType.StartingMonth = startingMonth;

                    if (i != sliding.Count - 1)
                    {
                        slidingPriceType.EndMonth = sliding[i];
                    }

                    AddValue(slidingPriceByProduct[orderValue.id], slidingPriceType);
                }
            }

            var output = slidingPriceByProduct
                .ToDictionary(k => k.Key, v => new RawPriceInfoType { SlidingPrice = v.Value });

            return output;

            void AddValue(IList<RawSlidingPriceType> model, RawSlidingPriceType value)
                => model.Add(value);
        }

        private async Task<IList<SelectionRawData>> GetRawData(Tree<Selection> selections)
        {
            var result = new List<SelectionRawData>();

            var data = await this.dataService.GetCable();

            DFS(selections);

            return result;

            void DFS(Tree<Selection> node)
            {
                foreach (Tree<Selection> child in node.children)
                {
                    DFS(child);
                }

                if (node.value.id != "root")
                {
                    var model = data
                    .ExportCatalogResponse
                    .Products
                    .Select(x => new SelectionRawData
                    {
                        id = x.Sku,
                        priceSliding = x.PriceSliding,
                        priceRepeated = x.PriceRepeated,
                        description = x.AdditionalText,
                        packageSubtypeId = x.PackageSubtypeId,
                        displayNameCart = x.DisplayNameCart,
                        price = x.Price
                    })
                    .FirstOrDefault(x => x.id == node.value.id);

                    result.Add(model);
                }
            }
        }

        private List<SlidingPriceType> MapToSlidingPrice(IList<RawSlidingPriceType> data)
        => data.Select(x =>
               {
                   return new SlidingPriceType
                   {
                       EndMonth = ConvertMonth(x.EndMonth),
                       StartingMonth = ConvertMonth(x.StartingMonth),
                       MonthlyPriceIncTax = x.MonthlyPriceIncTax,
                       MonthlyPriceNoTax = x.MonthlyPriceNoTax,
                       MonthlyPriceNoTaxSpecified = x.MonthlyPriceNoTaxSpecified,
                   };

                   string ConvertMonth(Month month)
                   {
                       return month switch
                       {
                           Month.notSet => null,
                           _ => ((int)month).ToString(),
                       };
                   }
               })
               .ToList();
    }
}

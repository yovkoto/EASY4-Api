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
            var dataModel = await this.dataService.GetCable();

            var rawData = OrderDFS();

            if (rawData.Count == 0)
            {
                return order;
            }

            IList<SelectionRawData> OrderDFS()
            {
                var result = new List<SelectionRawData>();

                DFS(order.selections, result);

                return result;

                void DFS(Tree<Selection> node, List<SelectionRawData> result)
                {
                    foreach (Tree<Selection> child in node.children)
                    {
                        DFS(child, result);
                    }

                    if (node.value.id != "root")
                    {
                        var model = dataModel
                        .ExportCatalogResponse
                        .Products
                        .Select(x => new SelectionRawData
                        {
                            id = x.Sku,
                            priceSliding = x.PriceSliding,
                            priceRepeated = x.PriceRepeated,
                            description = x.AdditionalText,
                            packageSubtypeId = x.PackageSubtypeId,
                            displayNameCart = x.DisplayNameCart
                        })
                        .FirstOrDefault(x => x.id == node.value.id);

                        if (model != null)
                        {
                            result.Add(model);
                        }
                    }
                }
            }

            var orderedValues = rawData
                .OrderBy(x => !string.IsNullOrEmpty(x.priceSliding))
                .ToList();

            var responsePrices = new List<RawSelectionPrices>();

            var additionalFee = orderedValues
                .Where(x => string.IsNullOrEmpty(x.priceSliding) && !string.IsNullOrEmpty(x.priceRepeated))
                .Sum(x => decimal.Parse(x.priceRepeated.Replace(',', '.')));

            var priceByProduct = new Dictionary<string, List<RawSelectionPrices>>();

            foreach (var orderValue in orderedValues)
            {
                priceByProduct.Add(orderValue.id, new List<RawSelectionPrices>());

                if (orderValue.priceSliding is null || orderValue.priceRepeated is null)
                {
                    continue;
                }

                var sliding = orderValue.priceSliding
                    .Split(':')
                    .Select(x => x == string.Empty ? 24 : int.Parse(x))
                    .ToList();

                var pricing = orderValue.priceRepeated
                     .Split(':', StringSplitOptions.RemoveEmptyEntries)
                     .Select(x => x.Replace(',', '.'))
                     .Select(x => decimal.Parse(x))
                     .ToList();

                for (int i = 0; i < sliding.Count; i++)
                {
                    (int, decimal) value = (sliding[i], pricing[i] + additionalFee);

                    AddValueInDataObj(responsePrices, value);
                    AddValueInDataObj(priceByProduct[orderValue.id], value);
                }

                void AddValueInDataObj(List<RawSelectionPrices> model, (int months, decimal prices) value)
                {
                    if (model.Any(x => x.Months == value.months))
                    {
                        for (int i = 0; i < model.Count; i++)
                        {
                            if (model[i].Months == value.months)
                            {
                                model[i].Prices += value.prices;
                                break;
                            }
                        }
                    }
                    else
                    {
                        model.Add(new RawSelectionPrices { Prices = value.prices, Months = value.months });
                    }
                }
            }

            var totalResponsePrices = new List<ResponseSelectionPrices>();
            var totalPriceByProduct = new Dictionary<string, List<ResponseSelectionPrices>>();

            AddValue(totalResponsePrices, responsePrices);

            foreach (var item in priceByProduct)
            {
                totalPriceByProduct.Add(item.Key, new List<ResponseSelectionPrices>());
                AddValue(totalPriceByProduct[item.Key], item.Value);
            }

            void AddValue(IList<ResponseSelectionPrices> model, IList<RawSelectionPrices> values)
            {
                values = values.OrderBy(x => x.Months).ToList();

                for (int i = 0; i < values.Count; i++)
                {
                    (string, decimal prices) value = i switch
                    {
                        0 => value = ($"{1}-{values[i].Months}", prices: values[i].Prices),
                        _ => value = ($"{values[i - 1].Months + 1}-{values[i].Months}", prices: values[i].Prices)
                    };

                    AddValueResponseDataObj(model, value);
                }

                void AddValueResponseDataObj(IList<ResponseSelectionPrices> model, (string months, decimal prices) value)
                {
                    model.Add(new ResponseSelectionPrices { Months = value.months, Prices = value.prices });
                }
            }

            UpdateDFS();

            order.totalPrices = totalResponsePrices;

            void UpdateDFS()
            {
                DFS(order.selections);

                void DFS(Tree<Selection> node)
                {
                    foreach (Tree<Selection> child in node.children)
                    {
                        DFS(child);
                    }

                    if (node.value.id != "root" && totalPriceByProduct.ContainsKey(node.value.id))
                    {
                        node.value.prices = totalPriceByProduct[node.value.id];

                        var modelWithUpdatedProps = rawData.FirstOrDefault(x => x.id == node.value.id);

                        node.value.type = modelWithUpdatedProps.packageSubtypeId;
                        node.value.name = modelWithUpdatedProps.displayNameCart;
                    }
                }
            }

            return order;
        }
    }
}

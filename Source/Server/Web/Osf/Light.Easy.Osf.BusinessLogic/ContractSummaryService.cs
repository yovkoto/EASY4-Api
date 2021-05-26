namespace Light.Easy.Osf.BusinessLogic
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Context;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Selections;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Common;
    using Light.Easy.Osf.Domain.ContractSummaryModels;
    using Light.Easy.Osf.Domain.DocumentModels;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Reflection;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    internal class ContractSummaryService : IContractSummaryService
    {
        private readonly IOrderService orderService;
        private readonly ICache cache;
        private readonly IPCatService pcatService;

        private ContainerCache containerCache;

        private IEnumerable<ProductDTO> basket;

        private OperationContext context;
        private ContractSummaryResult result = new ContractSummaryResult();

        public ContractSummaryService(IOrderService orderService,
            IPCatService pcatService,
            ICache cache)
        {
            this.orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
            this.pcatService = pcatService ?? throw new ArgumentNullException(nameof(pcatService));
            this.cache = cache;

            this.containerCache = new ContainerCache(this.cache);
        }

        public async Task<ContractSummaryResult> Prepare(OperationContext context)
        {
            this.context = context;

            var process = context.Model as ProcessDTO;

            this.result.cs = new cs()
            {
                ContractSummaryId = process.Id.ToString()
            };

            foreach (var order in process.Orders)
            {
                var container = this.InitializeContainer(order);

                await this.Process(container, order);

                this.result.cs.AddContainer(container);
            }

            return this.result;
        }

        List<ProductDTO> LoadBasket(OrderDTO order) 
        {
            var epm = ContainerContext.Current.Configuration.Global.Containers.Where(x => x.Key == Containers.EPM).FirstOrDefault();

            var basketResponse = NetHelper.Run(new NetRequest()
            {
                Method = HttpMethod.Post,
                Url = NetPath.Combine(epm.Url, "product/basket"),
                Headers = new Dictionary<string, string>
                {
                    {Constants.HttpHeaders.Authorization, $"{AuthTypes.Bearer} {this.context.Principal.GetToken()}"}
                    //{Constants.HttpHeaders.Authorization, $"{AuthTypes.Bearer} {EasyPrincipal.GetSystem().GetToken()}"}
                },
                Data = order.Selection
            });

            if (basketResponse.StatusCode == HttpStatusCode.OK)
            {
                return JsonConvert.DeserializeObject<List<ProductDTO>>(basketResponse.Raw);
            }

            return null;
        }

        IOsfContainer InitializeContainer(OrderDTO order)
        {
            switch (order.BrandId)
            {
                case BrandKeys.Dsl:
                    return (new csFixedNet()).Create();
                case BrandKeys.Vodafone:
                    return (new csMobilePostPaid()).Create();
                case BrandKeys.Cable:
                    return (new CableContractType()).Create();
                default:
                    throw new EasyException(ErrorCodes.Booking.InvalidLigType);
            };
        }

        /// <summary>
        /// Will create a new product for the specified containers
        /// </summary>
        /// <param name="container"></param>
        /// <returns></returns>
        IOsfProduct InitializeProduct(IOsfContainer container) =>
            container.GetContainerType() switch
            {
                EOsfContainerType.Cable => new CableContractTypeTariff(),
                EOsfContainerType.Fixed => new FixedNetContractTypeTariff(),
                EOsfContainerType.Mobile => new MobileContractTypeTariff(),
                _ => throw new EasyException(ErrorCodes.Internal.UnknownError)
            };

        IOsfHardware InitializeHardware(IOsfContainer container) =>
            container.GetContainerType() switch
            {
                EOsfContainerType.Cable => new MobileContractTypeHardware(),
                EOsfContainerType.Fixed => new MobileContractTypeHardware(),
                EOsfContainerType.Mobile => new MobileContractTypeHardware(),
                _ => throw new EasyException(ErrorCodes.Internal.UnknownError)
            };

        IOsfOption InitializeOption(IOsfContainer container) =>
            container.GetContainerType() switch
            {
                EOsfContainerType.Cable => new CableProductType(),
                EOsfContainerType.Fixed => new MobileProductType(),
                EOsfContainerType.Mobile => new FixedNetProductType(),
                _ => throw new EasyException(ErrorCodes.Internal.UnknownError)
            };

        async Task Process(IOsfContainer container, OrderDTO order) {
            var basket = this.LoadBasket(order);

            foreach (var product in basket)
            {
                var csOrder = container.GetOrder();

                var csProduct = this.InitializeProduct(container);

                await csProduct.ApplyPcat(csOrder, product.OsfKey, this.pcatService);

                var csHardware = this.InitializeHardware(container);

                await csHardware.ApplyPcat(csOrder, product.Hardware[0].OsfKey, this.pcatService, csProduct.MinimumRuntime.Runtime);

                foreach (var option in product.Options)
                {
                    var csOption = this.InitializeOption(container);

                    await csOption.ApplyPcat(csOrder, option.OsfKey, this.pcatService, csProduct.MinimumRuntime.Runtime);

                    if(this.ApplyMap(csOrder, product.OsfKey, option.OsfKey, csOption))
                        csProduct.AddOption(csOption);
                }

                csOrder.AddHardware(csHardware);

                csOrder.AddProduct(csProduct);

                foreach (var m in this.containerCache.Maps)
                    if (m.ContractSummaryType == Easy.Domain.Data.EOsfContractSummaryType.SetPrice)
                        this.ApplyPrice(csOrder, csProduct.Key, m);
                    else if (m.ContractSummaryType == Easy.Domain.Data.EOsfContractSummaryType.Bandwidth)
                        this.ApplyBandwidth(csOrder, csProduct.Key, m);

                this.Calculate(csOrder);

                this.ApplySlidingPrices(csOrder.Totals, csOrder.Prices);
            }
        }

        private void Calculate(IOsfOrder order, object entry = null) {
            if (entry == null)
            {
                order.Totals = new PriceInfoType();
                order.Prices = new PriceArray(24);

                entry = order;
            }

            PropertyInfo[] properties = entry.GetType().GetProperties();

            foreach (PropertyInfo property in properties)
            {
                try
                {
                    System.Diagnostics.Trace.WriteLine("Current:" + property.Name);


                    var current = property.GetValue(entry);

                    if (current != null)
                    {
                        if (property.PropertyType.GetInterface(typeof(IEnumerable<>).FullName) != null)
                        {
                            var all = current as object[];

                            if (all != null)
                                for (int i = 0; i < all.Length; i++)
                                {
                                    if (all[i] is IOsfWithPrice)
                                    {
                                        this.CalculateObject(order, all[i] as IOsfWithPrice);

                                        this.Calculate(order, all[i]);
                                    }
                                }
                        }
                        else
                        {
                            if (current is IOsfWithPrice)
                            {
                                this.CalculateObject(order, current as IOsfWithPrice);
                            }

                            this.Calculate(order, current);
                        }
                    }
                }
                catch (Exception e) {
                    System.Diagnostics.Trace.WriteLine(e);
                }
            }
        }

        private void CalculateObject(IOsfOrder order, IOsfWithPrice price) {
            this.ApplySlidingPrices(price.PriceInfo, price.Prices);

            this.ApplyTotals(order, price.PriceInfo, price.Prices);
        }

        private void ApplyTotals(IOsfOrder target, PriceInfoType source, PriceArray items) {
            if (source != null)
            {
                target.Totals.OneTimeTotalIncTax += source.OneTimeTotalIncTax;
            }
            else
            {
                for (int i = 0; i < items.Values.Length; i++)
                {
                    target.Prices.Values[i] += items.Values[i];
                }
            }
        }

        private void ApplySlidingPrices(PriceInfoType price, PriceArray items) {
            if (price == null)
                price = new PriceInfoType();

            if (items == null)
                return;

            decimal prev = decimal.MinValue;
            decimal cur = 0;
            int startMonth = 0, endMonth = 0;

            for (int i = 0; i < items.Values.Length; i++)
            {
                cur = items.Values[i];

                if (cur != prev && i > 0)
                {
                    price.AddSliding(startMonth + 1, i, prev);
                    startMonth = i;
                }

                prev = cur;
            }

            price.AddSliding(startMonth + 1, null, prev);
        }

        private bool ApplyMap(
            IOsfOrder order,
            string targetId,
            string sourceId,
            IOsfOption option) 
        {

            if (this.containerCache.Maps == null)
                throw new EasyException(ErrorCodes.Container.Osf.OsfMapsNull);

            var map = this.containerCache.Maps.Where(x => x.TargetId == targetId && x.SourceId == sourceId).FirstOrDefault();

            if (map == null)
                return true;

            if (map.ContractSummaryType == Easy.Domain.Data.EOsfContractSummaryType.Fee)
            {
                this.result.DebugInformation.Add($"Option({sourceId}) as fee");

                order.AddFee(new OsfFee()
                {
                    Name = option.Name,
                    Price = option.PriceInfo.OneTimeTotalIncTax
                });

                return false;
            }

            return true;
        }

        private void ApplyPrice(IOsfOrder order,
            string productKey,
            OsfPropertyMap map)
        {
            var target = order.Find(productKey, map.TargetId);

            //tyarget not found - probably not booked at all
            if (target == null)
                return;

            var source = this.pcatService.GetProductAsync(map.SourceId).Result;

            for (int i = 0; i < source.DiscountPeriodAmount; i++)
                target.Prices.Values[i] += source.Maf;

            this.result.DebugInformation.Add($"Apply price change from {map.SourceId} to {map.TargetId} = {source.Maf}");
        }

        private void ApplyBandwidth(IOsfOrder order,
            string productKey,
            OsfPropertyMap map)
        {
            var target = order.Find(productKey, map.TargetId);

            var source = this.pcatService.GetProductAsync(map.SourceId).Result;

            if (target is IOsfBandwidth)
            {
                var i = target as IOsfBandwidth;
                i.SetBandwidth(new OsfBandWidth() { 
                    UpMin = source.BandwidthUpMin,
                    UpMax = source.BandwidthUpMax,
                    UpAvg = source.BandwidthUpAvg,
                    DownMin = source.BandwidthDownMin,
                    DownMax = source.BandwidthDownMax,
                    DownAvg = source.BandwidthDownAvg,
                });
            }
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
                        var obj = await this.pcatService.GetProductAsync(x.OsfKey);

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
    }

    public static class ContractSummaryExtensions
    {
        public static async Task ApplyPcat(
            this object item,
            IOsfOrder order,
            string osfKey,
            IPCatService pcatService,
            int runtime = 0)
        {
            var pcat = await pcatService.GetProductAsync(osfKey);

            if (pcat == null)
                throw new EasyException(ErrorCodes.Container.Osf.OsfLoadPCatProduct);

            if (item is IOsfItem)
            {
                var i = item as IOsfItem;
                i.Name = pcat.Name;
                i.Key = osfKey;
            }

            if (item is IOsfItemWithFeature)
            {
                var i = item as IOsfItemWithFeature;
                i.Feature = pcat.SummaryText != null ? pcat.SummaryText.Split(',').ToList().Select(x => x.Trim()).ToArray() : null;
            }

            if (item is IOsfProduct)
            {
                var i = item as IOsfProduct;

                i.MinimumRuntime = new RuntimeType(pcat.MinimumContractDuration);
                i.CancellationPeriod = new RuntimeType(pcat.CancellationPeriod);

                i.Prices = new PriceArray(i.MinimumRuntime.Runtime, pcat.Maf);
            }

            if (item is IOsfWithPrice && runtime > 0)
            {
                var i = item as IOsfWithPrice;

                i.PriceInfo = new PriceInfoType()
                {
                    OneTimeTotalIncTax = pcat.Price
                };

                i.Prices = new PriceArray(runtime, pcat.Maf);
            }
        }

        public static EOsfContainerType GetContainerType(this IOsfContainer container)
        {
            if (container is csFixedNet)
                return EOsfContainerType.Fixed;
            else if (container is csMobilePostPaid)
                return EOsfContainerType.Mobile;
            else
                return EOsfContainerType.Cable;
        }
    }
}
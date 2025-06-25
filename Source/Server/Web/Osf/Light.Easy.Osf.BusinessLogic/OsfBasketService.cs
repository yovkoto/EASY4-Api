namespace Light.Easy.Osf.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.ContractSummary.Domain;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Brand;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Customer;
    using Light.Easy.Osf.Domain.Settings;
    using Light.Easy.Web.EPM.Domain.Messages;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    public class OsfBasketService : IOsfBasketService
    {
        private readonly IBus bus;
        private readonly IOsfCustomerService customerService;
        private readonly IPCatService pcatService;
        private readonly ICache cache;
        private readonly ILogger<OsfBasketService> logger;

        private OperationContext context;
        private CustomerResultModel customerData;
        private ContainerCache containerCache;

        private OsfSettings settings;

        public OsfBasketService(
            IBus bus,
            IOsfCustomerService customerService,
            IPCatService pcatService,
            ICache cache,
            IOptionsMonitor<OsfSettings> settings,
            ILogger<OsfBasketService> logger)
        {
            this.bus = bus;
            this.customerService = customerService;
            this.pcatService = pcatService;
            this.cache = cache;
            this.settings = settings.CurrentValue ?? throw new ArgumentNullException(nameof(settings));
            this.logger = logger;

            this.containerCache = new ContainerCache(this.cache);
        }

        public async Task<IEnumerable<KeyValuePair<Guid, ProductDTO>>> Prepare(OperationContext context)
        {
            this.context = context;

            var model = this.context.Model as CsProcess;

            await this.LoadCustomer(model);

            return await this.Compile();
        }

        public object SearchInventory(string needle, bool actual)
        {
            if (this.customerData.ProductInventory != null)
            {
                var arr = actual ? this.customerData.ProductInventory.Where(x => MsisdnHelper.ToGermanMsisdn(x.id) == MsisdnHelper.ToGermanMsisdn(this.customerData.Msisdn)).ToList()
                    : this.customerData.ProductInventory;

                foreach (var a in arr)
                {
                    if (a.products != null)
                    {
                        foreach (var p in a.products)
                        {
                            if (p.id == needle || p.productSerialNumber == needle)
                            {
                                return p;
                            }

                            if (p.productOffering != null && p.productOffering.id == needle)
                            {
                                return p;
                            }
                        }
                    }
                }
            }

            return null;
        }

        public IHasOsfKey SearchCustomer(string needle)
        {
            if (this.customerData == null || this.customerData.Products == null)
            {
                throw new EasyException(ErrorCodes.Container.Osf.OsfSearchInEmptyInventory);
            }

            foreach (var p in this.customerData.Products)
            {
                if (p.Id == needle || p.OsfKey == needle)
                {
                    return p;
                }

                if (p.Hardware != null)
                {
                    foreach (var h in p.Hardware)
                    {
                        if (h.Id == needle || h.OsfKey == needle)
                        {
                            return h;
                        }

                        // 2023-01-31 sm fix was Hardware
                        foreach (var o in p.Options)
                        {
                            if (o.Id == needle || o.OsfKey == needle)
                            {
                                return o;
                            }
                        }
                    }
                }
            }

            return null;
        }

        private async Task<IEnumerable<KeyValuePair<Guid, ProductDTO>>> Compile()
        {
            List<KeyValuePair<Guid, ProductDTO>> result = new List<KeyValuePair<Guid, ProductDTO>>();

            var model = this.context.Model as CsProcess;

            foreach (var o in model.Orders.OrderBy(x => x.Id))
            {
                // dont touch parent if otelo
                if (o.Id == Guid.Empty && o.BrandId == BrandKeys.Otelo)
                {
                    continue;
                }

                // 2022-03-10 sm, sp = remove epos services https://lightds.atlassian.net/jira/software/projects/EO/boards/31?selectedIssue=EO-1154
                // if (o.Id != Guid.Empty && this.NeedsParent(o))
                //    this.AppendFromParent(o, model);

                // translate with epm
                var products = await this.LoadOsfKeys(o);

                // 2022-01-01 for parent only - unable to load from epm so get it from installed
                // 2024-02-14 https://lightds.atlassian.net/browse/LDEV-307
                if (o.Id == Guid.Empty && products == null && !string.IsNullOrEmpty(this.customerData.CustomerId))
                {
                    /* 2025-01-21 sm: very tricky case (https://lightds.atlassian.net/jira/software/projects/LDEV/boards/49?assignee=5c4ddbfc69dc034ed80b68ce&selectedIssue=LDEV-1707).
                     * - product from epos is not present in our system.
                     * - CustSearch returns result but the IB not. 
                     * => to avoid missing CS -> continue with the newly booked product. e.g. skip this one
                     */
                    if (this.customerData.ProductInventory == null)
                    {
                        continue;
                    }

                    products = await this.GetBookedFromInstalled(this.customerData);
                }

                //v.g. 20240214 the same code block we used to have on row 193 but after https://lightds.atlassian.net/browse/LDEV-307
                // it will be the best to stop CS generate if we dont know the product in epm and we cant fetch it from INSTLB
                // a.t. 20240319 extended the null check because when we need a product from intalledBase and id it is null at this point- https://lightds.atlassian.net/browse/LDEV-520
                if (products == null &&
                    (string.IsNullOrEmpty(this.customerData.CustomerId) || this.customerData.ProductInventory == null))
                {
                    throw new EasyException(ErrorCodes.Container.Osf.OsfBasketProductNull);
                }

                // append services from installed
                // - cross selling -> add to parent
                // - normal -> add to current
                if (
                        (model.IsCrossSelling && o.Id == Guid.Empty && this.NeedsInstalled(o) && !string.IsNullOrEmpty(this.customerData.CustomerId))
                        ||
                        (o.Id != Guid.Empty && this.NeedsInstalled(o) && !string.IsNullOrEmpty(this.customerData.CustomerId)))
                {
                    if (!this.settings.CanSkipOsf || (this.settings.CanSkipOsf && this.customerData.ProductInventory != null))
                    {
                        this.AppendFromInstalled(ref products, this.customerData);
                    }
                }

                // 2023-02-09 sm => append services from epos https://lightds.atlassian.net/jira/software/projects/EO/boards/31?selectedIssue=EO-2321
                if (o.Id != Guid.Empty && o.ActivationType == EActivationType.updateContract)
                {
                    this.AppendFromEpos(ref products, model);
                }

                this.MapServices(products, this.customerData);

                // v.g. 20230721 if on depl day the HW logic for sogo and GK fails we can make isVVLThere = null and in the filter method nothing new will be done
                var isVVLThere = model.Orders.Where(x => x.ActivationType == EActivationType.updateContract && x.BrandId == BrandKeys.Vodafone).FirstOrDefault();

                if (o.Id == Guid.Empty && isVVLThere != null)
                {
                    await this.RemoveServicesNBA(products, o);
                }

                await this.Filter(products, o, model.Orders.Count == 2 ? isVVLThere : null);

                // after all remove services which are makret as toremove in UI
                if (o.Id != Guid.Empty && o.ServicesRemoveList != null && o.ServicesRemoveList.Where(x => !string.IsNullOrEmpty(x)).ToList().Count > 0)
                {
                    await this.RemoveServices(products, o);
                }

                // an order goes to CS if is not parent and if crossselling
                if (
                    o.Id != Guid.Empty
                    ||
                    (o.Id == Guid.Empty && model.IsCrossSelling))
                {
                    foreach (var product in products)
                    {
                        result.Add(new KeyValuePair<Guid, ProductDTO>(o.Id, product));
                    }
                }
            }

            return result;
        }

        private async Task<List<ProductDTO>> GetBookedFromInstalled(CustomerResultModel crm)
        {
            var result = new ProductDTO()
            {
                Options = new List<OptionDTO>()
            };

            var current = crm.BrandId == BrandKeys.Dsl ? crm.GetCurrentProductDSL() : crm.GetCurrentProduct();

            if (current == null || current.products == null)
            {
                return null;
            }

            var suitable = current.products.Where(x => x.productOffering != null && x.productOffering.contractSummaryVisibility).ToList();

            var p = suitable.Where(x => x.ProductCategory == Domain.InstalledBaseModels.EOsfProductCategory.Tariff).First();

            if (p.productOffering.id.EndsWith(VodafoneProductHardware.NoHardware))
            {
                result.Id = result.OsfKey = p.productOffering.id.Substring(0, p.productOffering.id.Length - 2);
                result.Hardware = new List<HardwareDTO>()
                {
                    new HardwareDTO()
                    {
                        Id = VodafoneProductHardware.NoHardware,
                        OsfKey = VodafoneProductHardware.NoHardware
                    }
                };
            }
            else
            {
                result.Id = result.OsfKey = p.productOffering.id.Substring(0, p.productOffering.id.Length - 3);
                result.Hardware = new List<HardwareDTO>()
                {
                    new HardwareDTO()
                    {
                        Id = p.productOffering.id.Substring(p.productOffering.id.Length - 3),
                        OsfKey = p.productOffering.id.Substring(p.productOffering.id.Length - 3)
                    }
                };
            }

            foreach (var o in suitable.Where(x => x.ProductCategory != Domain.InstalledBaseModels.EOsfProductCategory.Tariff))
            {
                result.Options.Add(new OptionDTO()
                {
                    Id = o.productOffering.id,
                    OsfKey = o.productOffering.id
                });
            }

            return new List<ProductDTO> { result };
        }

        private async Task RemoveServicesNBA(List<ProductDTO> products, CsOrder order)
        {
            List<string> hardcodedSocs = this.settings.NBAsocs.Split(';').ToList();
            foreach (var product in products)
            {
                product.Options = product.Options.Where(x => !hardcodedSocs.Contains(x.Id)).ToList();
            }
        }

        private async Task RemoveServices(List<ProductDTO> products, CsOrder order)
        {
            // 2022-02-14 sm no need for these brands
            if (order.BrandId == BrandKeys.Cable || order.BrandId == BrandKeys.Unity)
            {
                return;
            }

            // new dummy with tariff etc
            CsOrder dummy = new CsOrder();

            dummy.Selection = JsonConvert.DeserializeObject<CsTree>(JsonConvert.SerializeObject(order.Selection));

            // push the services to check
            dummy.Selection.Children[0].Children[0].Children = order.ServicesRemoveList
                .Where(x => !string.IsNullOrEmpty(x))
                .Select(x => new CsTree()
                {
                    Id = x
                }).ToList();

            var basketProducts = await this.LoadOsfKeys(dummy);

            foreach (var product in products)
            {
                foreach (var basketProduct in basketProducts)
                {
                    if (basketProduct.Options != null)
                    {
                        var toremove = basketProduct.Options.Select(x => x.OsfKey).ToList();

                        product.Options = product.Options.Where(x => !toremove.Contains(x.OsfKey)).ToList();

                        // 2022-03-30 sm special case vf
                        if (order.BrandId == BrandKeys.Vodafone && basketProduct.Options.Where(x => x.Id.StartsWith("VFAIO2MRK")).Count() > 0)
                        {
                            List<string> hardcoded = "VFAIO2MRK;KVFAIO2MRK;KVFGSAIOHKaDV_4_2017;KVFGSAIOHKaDV_8_4034".Split(';').ToList();
                            product.Options = product.Options.Where(x => !hardcoded.Contains(x.Id)).ToList();
                        }
                    }
                }
            }
        }

        private async Task LoadCustomer(CsProcess process)
        {
            var parent = process.GetParent();

            if (parent != null)
            {
                this.customerData = await this.customerService.Load(parent.BrandId, this.context.Clone(process.Customer), false);
            }
            else if (process.HasActivationTypeOnly(EActivationType.multiSimBooking))
            {
                this.customerData = await this.customerService.Load(BrandKeys.Vodafone, this.context.Clone(process.Customer), false);
            }
            else if (process.HasActivationTypeOnly(EActivationType.bookService) && process.HasBrandOnly(BrandKeys.Dsl))
            {
                this.customerData = await this.customerService.Load(BrandKeys.Dsl, this.context.Clone(process.Customer), false);
            }
        }

        private async Task Filter(List<ProductDTO> products, CsOrder order, CsOrder vvlOrder)
        {
            List<OptionDTO> options = new List<OptionDTO>();

            foreach (var product in products)
            {
                // not empty
                product.Options = product.Options.Where(x => !string.IsNullOrEmpty(x.OsfKey)).ToList();

                // reset for each product in the basket
                options = new List<OptionDTO>();

                // in pcat
                foreach (var o in product.Options)
                {
                    var pcat = await this.pcatService.GetProductAsync(o.OsfKey);

                    // https://lightds.atlassian.net/browse/EO-2699  v.g. 20230518
                    var epm = this.containerCache.Options.Select(x => x.OsfKey).Contains(o.OsfKey);
                    bool subServiceVVLCheckNeeded = false;
                    bool foundInSubServiceEPM = false;

                    // the logic is for vvltw
                    if (order.Id == Guid.Empty && vvlOrder != null)
                    {
                        subServiceVVLCheckNeeded = true;
                        var epmHWserCombo = this.containerCache.OptionMaps.Where(x => x.ProductKey == vvlOrder.Selection.Children[0].Id
                        && x.HardwareKey == vvlOrder.Selection.Children[0].Children[0].Id
                        && x.OptionOsfKey == o.OsfKey).FirstOrDefault();
                        if (epmHWserCombo != null)
                        {
                            foundInSubServiceEPM = true;
                        }
                    }

                    if (pcat != null && (order.BrandId == BrandKeys.Cable || order.BrandId == BrandKeys.Unity || order.BrandId.ToLower() == "kabel"))
                    {
                        options.Add(o);
                    }
                    else if (pcat != null && epm)
                    {
                        if (subServiceVVLCheckNeeded)
                        {
                            if (foundInSubServiceEPM)
                            {
                                options.Add(o);
                            }
                        }
                        else
                        {
                            options.Add(o);
                        }
                    }
                    else if (pcat != null && (o.OsfKey == "KVFAIO2MRK" || o.OsfKey == "KSOHOV15_1") && vvlOrder != null)
                    {
                        // v.g. 20230719 explanation why they are hardcoded in case SM is angry
                        // in general the upper limit to the book services from INSTB is based on the 2699
                        // only for these 2 services we want to skip this rule
                        // at the same time there is no record in azure options table with this osfkey KVFAIO2MRK
                        // more information regrading this topic  from freddy
                        // https://lightds.atlassian.net/browse/EO-2897
                        options.Add(o);

                        var epmGKrabat = this.containerCache.OptionMaps.Where(x => x.ProductKey == vvlOrder.Selection.Children[0].Id
                               && x.HardwareKey == vvlOrder.Selection.Children[0].Children[0].Id
                               && x.OptionKey.StartsWith(o.OsfKey == "KVFAIO2MRK" ? "VFAIO2MRK" : "SOHOV15_1")).FirstOrDefault();

                        if (epmGKrabat != null)
                        {
                            var epmOption = this.containerCache.Options.Where(x => x.OsfKey == epmGKrabat.OptionOsfKey).FirstOrDefault();
                            if (epmOption != null)
                            {
                                if (epmOption.OsfKey.Contains('!'))
                                {
                                    var splitted = epmOption.OsfKey.Split('!');
                                    epmOption.OsfKey = splitted[0];
                                }

                                options.Add(epmOption);
                            }
                        }
                    }
                    else if (pcat != null &&
                        vvlOrder != null &&
                        order.Id == vvlOrder.Id &&
                        (o.OsfKey.StartsWith("KVFAIO2MRK") || o.OsfKey.StartsWith("KSOHOV15_1")))
                    {
                        var epmGKrabat = this.containerCache.OptionMaps.Where(x => x.ProductKey == vvlOrder.Selection.Children[0].Id
                               && x.HardwareKey == vvlOrder.Selection.Children[0].Children[0].Id
                               && x.OptionKey.StartsWith(o.OsfKey == "KVFAIO2MRK" ? "VFAIO2MRK" : "SOHOV15_1")).FirstOrDefault();

                        if (epmGKrabat != null)
                        {
                            var epmOption = this.containerCache.Options.Where(x => x.OsfKey == epmGKrabat.OptionOsfKey).FirstOrDefault();
                            if (epmOption != null)
                            {
                                if (epmOption.OsfKey.Contains('!'))
                                {
                                    var splitted = epmOption.OsfKey.Split('!');
                                    epmOption.OsfKey = splitted[0];
                                }

                                options.Add(epmOption);
                            }
                        }
                    }
                }

                product.Options = options;
            }
        }

        private void MapServices(List<ProductDTO> products, CustomerResultModel crm)
        {
            if (crm == null || crm.ProductInventory == null)
            {
                return;
            }

            var current = crm.BrandId == BrandKeys.Dsl ? crm.GetCurrentProductDSL() : crm.GetCurrentProduct();

            // 2022-11-30 sm https://lightds.atlassian.net/jira/software/projects/EO/boards/31?selectedIssue=EO-2121
            if (current == null)
            {
                return;
            }

            var suitable = current.products.Where(x => x.productOffering != null && x.productOffering.contractSummaryVisibility).ToList();
            foreach (var product in products)
            {
                foreach (var o in product.Options)
                {
                    if (string.IsNullOrEmpty(o.OsfKey))
                    {
                        var c = suitable.Where(x => x.id == o.Id || x.productOffering.id == "K" + o.Id).FirstOrDefault();

                        if (c != null)
                        {
                            o.OsfKey = c.productOffering.id;
                        }
                    }
                }
            }
        }

        public bool NeedsInstalled(CsOrder order)
        {
            if (order.ActivationType == EActivationType.bookService
                || order.ActivationType == EActivationType.updateContract || order.ActivationType == EActivationType.multiSimBooking || order.ActivationType == EActivationType.vvlMitVfHardware)
            {
                return true;
            }

            return false;
        }

        public bool NeedsParent(CsOrder order)
        {
            if (order.ActivationType == EActivationType.bookService
                || order.ActivationType == EActivationType.updateContract)
            {
                return true;
            }

            return false;
        }

        private void AppendFromInstalled(
            ref List<ProductDTO> products,
            CustomerResultModel crm)
        {
            var current = crm.BrandId == BrandKeys.Dsl ? crm.GetCurrentProductDSL() : crm.GetCurrentProduct();

            // 2022-11-30 sm https://lightds.atlassian.net/jira/software/projects/EO/boards/31?selectedIssue=EO-2121
            if (current == null)
            {
                this.logger.LogInformation($"No tarif for {crm.Msisdn}");

                return;
            }

            var bookedProduct = current.products
                .Where(x => x.ProductCategory == Domain.InstalledBaseModels.EOsfProductCategory.Tariff)
                .Where(x => x.productOffering != null && x.productOffering.contractSummaryVisibility)
                .FirstOrDefault();

            if (bookedProduct == null)
            {
                throw new Exception(ErrorCodes.Container.Osf.OsfInstalledbaseNoProduct);
            }

            var booked = current.products
                .Where(x => x.ProductCategory == Domain.InstalledBaseModels.EOsfProductCategory.Option || x.ProductCategory == Domain.InstalledBaseModels.EOsfProductCategory.Discount)
                .Where(x => x.productOffering != null && x.productOffering.contractSummaryVisibility)
                .ToList();

            if (products == null)
            {
                products = new List<ProductDTO> { this.ProductDTOFromInstalled(bookedProduct) };
            }

            foreach (var b in booked)
            {
                bool first = false, second = false, third = true;
                if (products != null)
                {
                    for (int i = 0; i < products.Count; i++)
                    {
                        ProductDTO product = products[i];
                        string productId = product.Id;

                        if (!product.HasOption(b.productOffering.id.StartsWith("K") ? b.productOffering.id.Substring(1) : b.productOffering.id) && !product.HasOptionOsf(b.productOffering.id))
                        {
                            first = true;
                        }

                        if (first)
                        {
                            if (this.ValidateWithEpm(b))
                            {
                                second = true;
                            }

                            // 2022-06-27 sm + sp = gigakmbi gutschrift rabat check disabled hardcoded
                            // https://lightds.atlassian.net/jira/software/projects/EO/boards/31?selectedIssue=EO-1562 , https://lightds.atlassian.net/jira/software/projects/EO/boards/31?selectedIssue=EO-1563
                            if (second && !"KVFGSAIOHKaDV_4_2017;KVFGSAIOHKaDV_8_4034".Split(';').Contains(b.productSerialNumber))
                            {
                                var thelist = this.containerCache
                                    .OptionMaps.Select(x => new { ProductKey = x.ProductKey, OptionKey = x.OptionKey.IndexOf("!") > 0 ? x.OptionKey.Substring(0, x.OptionKey.IndexOf("!")) : x.OptionKey })
                                    .ToList();

                                if (
                                    thelist.Where(x => x.ProductKey == productId && x.OptionKey == b.id).Count() == 0
                                    ||
                                    thelist.Where(x => x.ProductKey == productId && x.OptionKey == this.NormalizeVodafoneKey(b.productSerialNumber)).Count() == 0)
                                {
                                    third = false;
                                }
                            }
                        }

                        if (first && second && third)
                        {
                            product.Options.Add(new OptionDTO() { Id = b.productOffering.id, OsfKey = b.productOffering.id });
                        }
                    }
                }
            }
        }

        private void AppendFromEpos(
            ref List<ProductDTO> products,
            CsProcess process)
        {
            try
            {
                foreach (var product in products)
                {
                    if (process != null && process.Customer != null && process.Customer.Contracts != null)
                    {
                        var p = process.Orders.Where(x => x.Id == Guid.Empty).FirstOrDefault();
                        var nbaSOCS = this.settings.NBAsocs.Split(';').ToList();

                        if (product != null
                            && product.Options != null
                            && p != null
                            && p.Selection != null
                            && p.Selection.Children != null
                            && p.Selection.Children.Count > 0
                            && p.Selection.Children[0].Children != null)
                        {
                            foreach (var o in p.Selection.Children[0].Children[0].Children)
                            {
                                if (!product.Options.Select(x => x.Id).Contains(o.Id) && !nbaSOCS.Contains(o.Id))
                                {
                                    product.Options.Add(new OptionDTO() { Id = o.Id });
                                }
                            }
                        }
                    }
                }
            }
            finally
            {
            }
        }

        private string NormalizeVodafoneKey(string key)
        {
            if (key != null)
            {
                if (key.StartsWith("K"))
                {
                    return key.Substring(1);
                }
            }

            return key;
        }

        private bool ValidateWithEpm(Domain.InstalledBaseModels.Product product)
        {
            if (this.containerCache.Options.Select(x => x.Id).Contains(product.id))
            {
                return true;
            }

            if (this.containerCache.Options.Select(x => x.OsfKey).Contains(product.id))
            {
                return true;
            }

            if (this.containerCache.Options.Select(x => x.OsfKey).Contains("K" + product.id))
            {
                return true;
            }

            if (product.productOffering != null && this.containerCache.Options.Select(x => x.OsfKey).Contains(product.productOffering.id))
            {
                return true;
            }

            if (this.containerCache.Maps.Where(x => x.SourceId == product.id || x.TargetId == product.id).Count() > 0)
            {
                return true;
            }

            if (this.containerCache.Maps.Where(x => x.SourceId == "K" + product.id || x.TargetId == "K" + product.id).Count() > 0)
            {
                return true;
            }

            return false;
        }

        private ProductDTO ProductDTOFromInstalled(Domain.InstalledBaseModels.Product product)
        {
            var ph = VodafoneProductHardware.Parse(product.productOffering.id);

            return new ProductDTO()
            {
                Id = ph.Id,
                OsfKey = ph.Id,
                Hardware = new List<HardwareDTO>()
                {
                    new HardwareDTO()
                    {
                        Id = ph.Hardware,
                        OsfKey = ph.Hardware,
                    }
                },
                Options = new List<OptionDTO>()
            };
        }

        private void AppendFromParent(CsOrder order, CsProcess process)
        {
            var parent = process.Orders.Where(x => x.Id == Guid.Empty).First();

            foreach (var s in parent.Selection.Children[0].Children[0].Children)
            {
                if (!order.Selection.Children[0].Children[0].HasChild(s.Id))
                {
                    order.Selection.Children[0].Children[0].Children.Add(new CsTree() { Id = s.Id });
                }
            }
        }

        private async Task<List<ProductDTO>> LoadOsfKeys(CsOrder order)
        {
            // 2022-02-14 sm cable&unity are being directly transformed to ProductDTO
            // 2024-10-31 gp vfb is also being directly transformed to ProductDTO
            // 2024-11-05 sm: vfb like other vf, since missing hardware etc.
            if (order.IsCableUnity)
            {
                return await this.LoadOsfKeysCableOrVfb(order);
            }

            if (order.IsVfb)
            {
                // ensure there is no rvn.scu in the basket products.
                order.Selection.Children.ForEach(x => x.OsfKey = null);
            }

            var client = this.bus.CreateRequestClient<ILoadBasketRequest>();

            using (var request = client.Create(new
            {
                CorrelationId = this.context.Id,
                Context = order
            }))
            {
                var response = await request.GetResponse<ILoadBasketResponse>();

                return response.Message.Products != null ? response.Message.Products.ToList() : null;
            }
        }

        /// <summary>
        /// Will map a cable order with pcat
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private async Task<List<ProductDTO>> LoadOsfKeysCableOrVfb(CsOrder order)
        {
            var result = new List<ProductDTO>();
            foreach (var selection in order.Selection.Children)
            {
                ProductDTO product = new ProductDTO()
                {
                    Id = selection.Id,
                    OsfKey = selection.OsfKey,
                    Hardware = new List<HardwareDTO>(),
                    Options = new List<OptionDTO>(),
                    BrandId = order.BrandId
                };

                await this.AddOsfKeysCableOrVfb(product, order.Selection.Children[0].Children);

                result.Add(product);
            }

            return result;
        }

        private async Task AddOsfKeysCableOrVfb(ProductDTO product, List<CsTree> children)
        {
            var hw = this.containerCache.Hardware.Select(x => x.CombinedKey).ToList();

            foreach (var c in children)
            {
                // 2022-02-14 sm rufnummerneuvergabe without osfkey
                if (string.IsNullOrEmpty(c.OsfKey))
                {
                    continue;
                }

                var pc = await this.pcatService.GetProductAsync(c.OsfKey);

                if (pc == null)
                {
                    logger.LogInformation($"gp test => problematic OSF key - {c.OsfKey}");

                    throw new EasyException(ErrorCodes.Container.Osf.OsfPcatNoProduct);
                }
                else
                {
                    // 2022-02-15 sm -> PCAT not reliable, wlan_vodafone_station_gratis delivered als Option
                    // if (pc.PackageSubtypeId.ToLower() == "hardware")
                    var containsBrandId = hw.Any(h => h.EndsWith(product.BrandId));


                    // g.p. Ensure cable brand is checked no matter how it is spelled
                    if (product.BrandId == BrandKeys.Cable || product.BrandId == BrandKeys.Cable2)
                    {
                        containsBrandId = hw.Any(h => h.EndsWith(BrandKeys.Cable)) || hw.Any(h => h.EndsWith(BrandKeys.Cable2));
                    }

                    if (hw.Any(h => h.StartsWith(c.Id)) && containsBrandId)
                    {
                        product.Hardware.Add(new HardwareDTO() { Id = c.Id, OsfKey = c.OsfKey });
                    }
                    else
                    {
                        product.Options.Add(new OptionDTO() { Id = c.Id, OsfKey = c.OsfKey });
                    }

                    if (c.Children != null && c.Children.Count > 0)
                    {
                        await this.AddOsfKeysCableOrVfb(product, c.Children);
                    }
                }
            }
        }
    }
}

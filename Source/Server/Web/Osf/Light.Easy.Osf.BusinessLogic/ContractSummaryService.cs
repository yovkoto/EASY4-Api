namespace Light.Easy.Osf.BusinessLogic
{
    using Light.Easy.ContractSummary.Domain;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Brand;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.BusinessLogic.Models;
    using Light.Easy.Osf.DataAccess.Abstractions;
    using Light.Easy.Osf.Domain.BundleModels;
    using Light.Easy.Osf.Domain.Common;
    using Light.Easy.Osf.Domain.ContractSummaryModels;
    using Light.Easy.Osf.Domain.CustomerSearchModels;
    using Light.Easy.Osf.Domain.DocumentModels;
    using Light.Easy.Osf.Domain.InstalledBaseModels;
    using Light.Easy.Osf.Domain.Settings;
    using LigReference;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Text;
    using System.Threading.Tasks;
    using System.Xml;
    using System.Xml.Serialization;
    using static Light.Easy.Domain.Common.Constants;

    internal class ContractSummaryService : IContractSummaryService
    {
        private readonly ICache cache;
        private readonly IPCatService pcatService;
        private readonly ILigService ligService;
        private readonly IContractSummaryRepository contractSummaryRepository;
        private readonly IHttpHelperService httpHelperService;

        private static ContainerCache containerCache;

        private IEnumerable<KeyValuePair<Guid, ProductDTO>> basket;

        private OperationContext context;
        private ContractSummaryModel result = new ContractSummaryModel();
        private readonly ILogger logger;
        private readonly OsfSettings settings;
        private readonly IBus bus;
        private readonly IOsfBasketService basketService;

        public static readonly int DefaultRuntime = 24;

        public ContractSummaryService(
            IPCatService pcatService,
            ICache cache,
            ILigService ligService,
            ILogger<ContractSummaryService> logger,
            IHttpHelperService httpHelperService,
            IOptionsMonitor<OsfSettings> settings,
            IBus bus,
            IOsfBasketService basketService,
            IContractSummaryRepository contractSummaryRepository)
        {
            this.pcatService = pcatService ?? throw new ArgumentNullException(nameof(pcatService));
            this.cache = cache;
            this.basketService = basketService;
            this.ligService = ligService;
            this.logger = logger;
            this.httpHelperService = httpHelperService;
            this.settings = settings.CurrentValue ?? throw new ArgumentNullException(nameof(settings));
            this.bus = bus;
            this.contractSummaryRepository = contractSummaryRepository;

            if (ContractSummaryService.containerCache == null || ContainerCache.NeedReloadAsync(cache).GetAwaiter().GetResult())
            {
                ContractSummaryService.containerCache = new ContainerCache(this.cache);
            }
        }

        public async Task<Domain.Entities.ContractSummary> Confirm(OperationContextTyped<ConfirmSummaryRequestModel> request)
        {
            var csEntity = await this.contractSummaryRepository.GetByKey(request.GetModel().ContractSummaryId)
                            ?? throw new Easy.Domain.Shared.Error.EasyException(ErrorCodes.Container.Osf.OsfContractSummaryNotFoundInDb);

            ContractSummaryModel res = JsonConvert.DeserializeObject<ContractSummaryRequestModel>(csEntity.Request).ToContractSummaryModel();

            res.communicationConfiguration.archiv = true;

            res.communicationConfiguration.kommunikationDurchfuehren = false;

            Domain.DocumentModels.cs cs = res.cs;

            ConfirmSummaryRequestModel model = request.GetModel();

            foreach (var order in model.Orders)
            {
                if (order.BrandId == BrandKeys.Vodafone)
                {
                    cs.MobilePostPaid.OrderNumber = order.OrderNumber;
                }
                else if (order.BrandId == BrandKeys.Cable)
                {
                    cs.Cable[0].OrderNumber = order.OrderNumber;
                }
                else if (order.BrandId == BrandKeys.Dsl || order.BrandId == BrandKeys.Tivano)
                {
                    cs.FixedNet.OrderNumber = order.OrderNumber;
                }
            }

            if (model.Orders.Count > 1 && res.communicationOrder.MasterData.DispatchInfo.Receiver.MultiKundennummern != null && res.communicationOrder.MasterData.DispatchInfo.Receiver.MultiKundennummern.Kundennummer != null)
            {
                var indexOrder = model.Orders.FindIndex(x => x.BrandId == BrandKeys.Vodafone);

                var indexMultiVF = res.communicationOrder.MasterData.DispatchInfo.Receiver.MultiKundennummern.Kundennummer
                    .Select((obj, index) => new { Object = obj, Index = index })
                    .FirstOrDefault(x => x.Object.art == EContractSummaryCustomerType.BAN.ToString());

                if (indexOrder != -1 && indexMultiVF != null)
                {
                    res.communicationOrder.MasterData.DispatchInfo.Receiver.MultiKundennummern.Kundennummer[indexMultiVF.Index].Value = model.Orders[indexOrder].OrderNumber;
                }
            }
            else // (model.Orders.Count == 1) kp fix: https://lightds.atlassian.net/browse/EO-2818
            {
                EActivationType activationType;

                var compare = Enum.TryParse(model.Orders[0].activationType, out activationType);

                if (model.Orders[0].BrandId == BrandKeys.Vodafone && compare)
                {
                    if (activationType == EActivationType.actDefault || activationType == EActivationType.portDefault || activationType == EActivationType.creditDebitChange)
                    {
                        res.communicationOrder.MasterData.DispatchInfo.Receiver.Kundennummer = model.Orders[0].OrderNumber;
                    }
                }
            }



            /*
             * 2023-04-03 sm -> we confirm only the orders that are part of the request, e.g. DSL customer books VF and in entity are both stored
             */
            var process = JsonConvert.DeserializeObject<OperationContextTyped<CsProcess>>(csEntity.Context);

            process.GetModel().Orders = process.GetModel().Orders
                .Where(x => model.Orders.Select(y => y.OrderId).ToList()
                .Contains(x.Id))
                .ToList();

            var ligResp = await (this.ligService as LigService).SendRequestToLig(
                res.communicationConfiguration,
                res.communicationOrder,
                res.cs,
                process,
                model);

            csEntity.ArchivedContractSummaryId = ligResp.ContractId;

            return csEntity;
        }

        public async Task<object> Process(OperationContext context, bool sendToLig)
        {
            var result = (await this.Prepare(context)) as ContractSummaryModel;

            if (sendToLig)
            {
                var data = await this.ligService.SendDocument(result);

                result.Lig = data;
            }

            return result;
        }

        public async Task<object> Prepare(OperationContext context)
        {
            this.context = context;

            var process = context.Model as CsProcess;

            // 2025-07-16 sm: proper orders should have the appropriate activationType.
            // process.Orders = process.Orders.Where(x => x.ActivationType != EActivationType.undefined).ToList();

            // 2021-12-22 sm: split cable orders in separate items so tehy appear on separate CS
            // 2024-12-09 sm: vf added.
            // 2025-07-16 sm: split config.
            this.SplitOrders(ref process);

            // 2022-04-04 sm do some magic to cable Tv orders if necessarry
            this.ApplyCableTv(ref process);

            // 2022-02-14 sm vf crosselling should be filtered - in case vf-vf
            process = this.FilterOrders(process);

            this.result.cs = new cs()
            {
                ContractSummaryId = process.Id.ToString()
            };

            this.basket = (await this.basketService.Prepare(context)).ToList();

            foreach (var order in process.Orders.OrderBy(x => x.Id))
            {
                var temp = this.basket.Where(x => x.Key == order.Id).FirstOrDefault();

                // parent orders will be removed in some cases so if not found in basket then dont process it
                if (temp.Value == null)
                {
                    continue;
                }

                var container = this.InitializeContainer(order);

                order.InCurrent = process.InCurrent;

                await this.Process(container, order);

                this.result.cs.AddContainer(container);
            }

            if (process.Orders.Count == 1) // v.g. 19.07.2021 monitor this section, probably not needed since we map this section in the xml individually by containertype, for multicase is not usable
            {
                // this.ConfigureCommunication(this.result, process);
            }

            var test = JsonConvert.SerializeObject(this.result.cs);

            return this.result;
        }

        private CsProcess FilterOrders(CsProcess process)
        {
            // a Vf customer can start crosseliing but it's not a crosseslling
            if (process.HasBrandOnly(BrandKeys.Vodafone) && process.IsCrossSelling)
            {
                // no more as crosselling
                process.IsCrossSelling = false;

                // but
                process.NeedsCustomerId = true;

                process.Orders = process.Orders.Where(x => x.Id != Guid.Empty).ToList();
            }

            return process;
        }

        private void SplitOrders(ref CsProcess process)
        {
            List<Guid> toremove = new List<Guid>();

            List<CsOrder> list = new List<CsOrder>();

            for (int i = 0; i < process.Orders.Count; i++)
            {
                var o = process.Orders[i];

                // 2025-07-16 sm: special case of multisim+singletarif.
                if (o.BrandId == BrandKeys.Vodafone && o.Selection.Children.Count == 1 && o.Config != null && o.Config.Count > 1)
                {
                    list.AddRange(o.Config.Select(x => new CsOrder()
                    {
                        Id = Guid.NewGuid(),
                        BrandId = o.BrandId,
                        ActivationType = o.ActivationType,
                        RvnId = o.RvnId,
                        Sim = new List<SimCardDTO>() { new SimCardDTO() { Serial = x.Sim } },
                        Selection = o.Selection
                    }).ToList());

                    toremove.Add(o.Id);
                }

                // 2025-07-16 sm: special case of multisim+multitarif.
                if (o.BrandId == BrandKeys.Vodafone && o.Selection.Children.Count > 1 && o.Config != null && o.Config.Count > 1)
                {
                    var all = o.Config.Select(x => new CsOrder()
                    {
                        Id = Guid.NewGuid(),
                        BrandId = o.BrandId,
                        ActivationType = o.ActivationType,
                        RvnId = o.RvnId,
                        Sim = new List<SimCardDTO>() { new SimCardDTO() { Serial = x.Sim } },
                        Selection = o.Selection.Children.Where(y => y.OrderId == x.OrderId).First().ToSingle()
                    }).ToList();

                    list.AddRange(all);

                    // remove current since can be multiple
                    toremove.Add(o.Id);

                    // remove other orders which are part of the basket but are grouped in the current config.
                    toremove.AddRange(all.Where(x => !toremove.Contains(x.Id)).Select(x => x.Id).ToList());
                }

                // 2024-12-09 sm: LDEV-1614
                if (!toremove.Contains(o.Id) && (o.BrandId == BrandKeys.Cable || o.BrandId == BrandKeys.Vodafone || o.BrandId == BrandKeys.VodafoneBusiness))
                {
                    if (o.Selection.Children.Count > 1)
                    {
                        for (int j = 1; j < o.Selection.Children.Count; j++)
                        {
                            process.Orders.Add(new CsOrder()
                            {
                                Id = Guid.NewGuid(),
                                BrandId = o.BrandId,
                                ActivationType = o.ActivationType,
                                RvnId = o.RvnId, // 2024-12-09 sm: important for vfb pcat
                                Selection = new CsTree()
                                {
                                    Children = new List<CsTree>()
                                    {
                                        o.Selection.Children[j]
                                    }
                                }
                            });
                        }

                        o.Selection.Children = o.Selection.Children.Take(1).ToList();
                    }
                }
            }

            if (toremove.Count > 0)
            {
                process.Orders = process.Orders.Where(x => !toremove.Contains(x.Id)).ToList();
            }

            if (list.Count > 0)
            {
                process.Orders.AddRange(list);
            }
        }

        private void ApplyCableTv(ref CsProcess process)
        {
            // 2023-05-17 sm + fk -> disabled because of https://lightds.atlassian.net/jira/software/projects/EO/boards/31?selectedIssue=EO-2676
            return;

            foreach (var o in process.Orders)
            {
                if (o.BrandId == BrandKeys.Cable)
                {
                    var p = ContractSummaryService.containerCache.Products.Where(x => x.Id == o.Selection.Children[0].Id).FirstOrDefault();

                    var key = o.Selection.Children[0].OsfKey;

                    // 2022-04-28 sm check length added because of tv_vodafone = CKH8
                    if (p != null && p.CategoryId == (int)EProductCategory.Tv && key.StartsWith("C"))
                    {
                        if (key.Length >= 7)
                        {
                            o.Selection.Children[0].OsfKey = string.Format(
                                "{0}:{1}",
                                key.Substring(1, 3),
                                key.Substring(4));
                        }
                        else
                        {
                            o.Selection.Children[0].OsfKey = key.Substring(1);
                        }
                    }
                }
            }
        }

        private void ApplyCustomerType(KommunikationsAuftrag data, OrderDTO order)
        {
            EContractSummaryCustomerType type = EContractSummaryCustomerType.NULL;

            if (order.BrandId == BrandKeys.Vodafone)
            {
                type = EContractSummaryCustomerType.BAN;
            }
            else if (order.BrandId == BrandKeys.Cable)
            {
                type = EContractSummaryCustomerType.VKD;
            }
            else if (order.BrandId == BrandKeys.Dsl)
            {
                type = EContractSummaryCustomerType.CCB;
            }

            data.MasterData.DispatchInfo.Receiver.KundennummerArt = type.ToString();

            data.MasterData.DispatchInfo.Receiver.Kundenklasse = "KDR"; // KAD ist kein CommonLayout zugeordnet. v.g.
        }

        private async Task<ProductInventory> LoadCustomerFromCustomerSearchAndInstallBase(CustomerDTO customer, Guid mainOperationId, string brandKey = null)
        {
            try
            {
                // Random rnd = new Random();
                ProductInventory inventory = new ProductInventory();
                CustomerRequestModel modelCS = new CustomerRequestModel()
                {
                    phoneNumber = customer.Contracts[0].Msisdn, // API is ok even if the number might be witha  separated area code e.g. 0171  12345
                    givenName = customer.Firstname,
                    familyName = customer.Surname,
                    city = customer.Address.City,
                    postalCode = customer.Address.Zip,
                    birthDate = customer.Birthday?.ToString(Defaults.DefaultDateFormatIso),
                    ParentOperationId = mainOperationId
                };

                InstalledBaseRequestModel modelIB = new InstalledBaseRequestModel()
                {
                    ParentOperationId = mainOperationId,
                    phoneNumber = MsisdnHelper.ToGermanMsisdn(customer.Contracts[0].Msisdn)
                };

                var processedEndPoint = 0;
                string osfCustomerId = string.Empty;

                var endPoint = "/search";
                var resp = await this.httpHelperService.MakeRequest<CustomerResponseModel>(modelCS, this.settings.CustomerSearch, endPoint);
                if (resp.Ok)
                {
                    CustomerResponseModel respModel = JsonConvert.DeserializeObject<CustomerResponseModel>(resp.Data.ToString());

                    // the possibilities are the customer might have a VF contract and  a kabel contract , find the vf one, also isnide the account[] we might have double info about 2 vf contracts
                    // the good things is customerid is always the same in this two vf contracts
                    Domain.CustomerSearchModels.Customer customerFromCustomerSearch = new Domain.CustomerSearchModels.Customer();

                    if (brandKey != null && brandKey == BrandKeys.Dsl)
                    {
                        customerFromCustomerSearch = respModel.Customers.FirstOrDefault(x => x.Account.ToList()[0].Name == "Fixed");

                        if (string.IsNullOrEmpty(customer.CustomerId) && customerFromCustomerSearch != null)
                        {
                            customer.CustomerId = customerFromCustomerSearch.Id.ToNummericString();
                        }
                    }
                    else
                    {
                        customerFromCustomerSearch = respModel.Customers.FirstOrDefault(x => x.Account.ToList()[0].Name == "Mobile");
                    }

                    if (customerFromCustomerSearch != null && customerFromCustomerSearch.ContactMedium != null)
                    {
                        var addressFromCustomerSearch = customerFromCustomerSearch.ContactMedium.FirstOrDefault(x => x.MediumType == "Address");

                        if (addressFromCustomerSearch != null)
                        {
                            customer.Address.Id = addressFromCustomerSearch.Characteristic.ToList().Select(x => x.Id).First();
                            osfCustomerId = customerFromCustomerSearch.Id;
                            processedEndPoint = 1;
                        }
                    }
                }

                if (processedEndPoint == 1)
                {
                    endPoint = "/installedbase";
                    modelIB.osfCustomerId = osfCustomerId;
                    var respIB = await this.httpHelperService.MakeRequest<Stream>(modelIB, this.settings.InstalledBase, endPoint);
                    if (respIB.Ok)
                    {
                        StreamReader reader = new StreamReader(respIB.Data as Stream);
                        string json = reader.ReadToEnd();

                        if (!string.IsNullOrEmpty(json))
                        {
                            var respModel = JsonConvert.DeserializeObject<InstalledBaseResponseModel>(json);

                            var productInventory = new ProductInventory();

                            if (brandKey != null && brandKey == BrandKeys.Dsl)
                            {
                                productInventory = respModel.productInventory.ToList().FirstOrDefault(x => x.productLineCategory == OSFBookedContractCategory.DSL);
                            }
                            else
                            {
                                productInventory = respModel.productInventory.ToList().FirstOrDefault(x => x.productLineCategory == OSFBookedContractCategory.MobilePostpaid);
                            }

                            customer.PartyId = productInventory.partyId;
                            customer.ProductInventoryIdFromInstallBase = productInventory.id;
                            inventory = productInventory;
                        }
                    }
                }

                if (brandKey == null) // for dsl we need it
                {
                    // 2021-12-14 sm, js - remove products etc because of SpeedUp 1 GB in vf vvl
                    inventory.products = inventory.products.Where(x => x.ProductCategory == EOsfProductCategory.Tariff).ToList();
                }

                return inventory;
            }
            catch (Exception e)
            {
                this.logger.LogError($"Cannot load customer from installbase: {e}");
                throw new EasyException(ErrorCodes.Container.Osf.OsfInstallbaseCustomerSearchProblem, e);
            }
        }

        private async Task<List<IEnumerable<ProductDTO>>> LoadGigakombiEligibility(CustomerDTO customer, List<IEnumerable<ProductDTO>> contracts, Guid mainOperationId)
        {
            try
            {
                Random rnd = new Random();
                var endPoint = "/bundle/eligibility";
                var headerModel = new BundleRequestModel
                {
                    ParentOperationId = mainOperationId,
                };

                var bodyModel = new BundleEligibilityRequestModel();
                bodyModel.offerContainer = new List<OfferContainer>();
                var containers = new List<OfferContainer>();

                contracts.ForEach(x =>
                {
                    if (x.ToList()[0].BrandId == BrandKeys.Vodafone && x.ToList()[0].ActivationType == EActivationType.updateContract)
                    {
                        List<ProductDTO> basketExistingContract = x.ToList();
                        ProductDTO product = basketExistingContract[0]; // for now it always will be one product existing

                        OfferContainer container = new OfferContainer();
                        container.productLineCategory = OSFBookedContractCategory.MobilePostpaid;
                        container.processContext = OSFGigakombiEligibilityContextType.ExistingContract;
                        container.partyId = customer.PartyId; // partyid is present only in the bookedcontract
                        container.tariff = product.OsfKey;
                        container.tariffs = new List<string> { product.OsfKey };
                        container.cartItemSkus = new List<string>();
                        var cartItems = new List<string>();
                        cartItems.Add(product.OsfKey); // according to the docu they want the product here too.....
                        cartItems.AddRange(product.Options.Select(x => x.OsfKey));

                        container.phoneNumber = customer.Contracts[0].Msisdn;
                        container.serviceLineId = customer.ProductInventoryIdFromInstallBase;

                        container.cartItemSkus = cartItems;

                        containers.Add(container);
                    }
                    else if (x.ToList()[0].BrandId == BrandKeys.Dsl && x.ToList()[0].ActivationType == EActivationType.actDefault)
                    {
                        List<ProductDTO> basketExistingContract = x.ToList();
                        ProductDTO product = basketExistingContract[0]; // for now dsl does not offer multiple product select

                        OfferContainer container = new OfferContainer();
                        container.productLineCategory = OSFBookedContractCategory.DSL;
                        container.processContext = OSFGigakombiEligibilityContextType.NewContract;
                        container.partyId = null;
                        container.tariff = product.OsfKey;
                        container.tariffs = null;
                        container.serviceAddress = new ServiceAddress()
                        {
                            city = customer.Address.City,
                            postCode = customer.Address.Zip,
                            streetName = customer.Address.Street,
                            streetNr = customer.Address.Nr,

                            // locality = "Munchen", //???????? lets move it for now //its not working with this
                            // addressId = customer.Address.Id // lets move it for now //its not working with this
                        };
                        container.cartItemSkus = new List<string>();
                        var cartItems = new List<string>();
                        cartItems.Add(product.OsfKey);
                        cartItems.Add(product.Hardware[0].OsfKey); // for now only 1 hardware  for dsl
                        cartItems.AddRange(product.Options.Select(x => x.OsfKey));
                        container.phoneNumber = customer.Contracts[0].Msisdn;
                        container.serviceLineId = customer.ProductInventoryIdFromInstallBase;

                        container.cartItemSkus = cartItems;

                        containers.Add(container);
                    }
                    else if (x.ToList()[0].BrandId == BrandKeys.Cable && x.ToList()[0].ActivationType == EActivationType.actDefault)
                    { // for now in this case where we do crosseling  kabel multibasekt case will not be possible cuz we will limit the GK UI
                      // maybe in the future kabel multibcase should have the kip product as a third separated element
                    }
                    else if (x.ToList()[0].BrandId == BrandKeys.Vodafone && x.ToList()[0].ActivationType == EActivationType.actDefault)
                    {
                    }
                });

                bodyModel.offerContainer = containers;

                // var test  = JsonConvert.SerializeObject(bodyModel, new JsonSerializerSettings { Formatting = Newtonsoft.Json.Formatting.Indented });
                // bodyModel = JsonConvert.DeserializeObject<BundleEligibilityRequestModel>(, new JsonSerializerSettings { Formatting = Newtonsoft.Json.Formatting.Indented });
                var respBE = await this.httpHelperService.MakeRequest<Stream>(headerModel, this.settings.InstalledBase, endPoint, bodyModel);
                if (respBE.Ok)
                {
                    StreamReader reader = new StreamReader(respBE.Data as Stream);
                    string json = reader.ReadToEnd();
                    var respModel = JsonConvert.DeserializeObject<BundleEligibilityResponseModel>(json);
                    var isBundleEligible = respModel.isBundleEligible;
                    if (isBundleEligible)
                    {
                        var oCtariffsIds = respModel.offerContainer.Select(x => x.tariff); // from Bundel tarrifs ids
                        foreach (var t in oCtariffsIds)
                        {
                            var cotract = contracts.Where(x => x.Any(y => y.OsfKey == t)); // from our contracts osfKeys
                            if (cotract.Count() > 0)
                            {
                                var productOffer = respModel.offerContainer.Where(x => x.tariff == t); // take tariff object
                                var productOffering = productOffer.ToList()
                                    .Select(x =>
                                        x.productOffering
                                            .Where(p => p.action == "ADD" && p.contractSummaryVisibility));

                                if (productOffering.Count() > 0)
                                {
                                    // bundle adds options or hardwares to posible tariffs. Bundle dont add tariffs.
                                    var curentCotract = cotract.ToList().FirstOrDefault().FirstOrDefault();
                                    var options = productOffering.ToList().First()
                                        .Where(x => x.category == OSFProductInventoryCategory.Option)
                                        .Select(x => new OptionDTO
                                        {
                                            OsfKey = x.id,
                                        }).ToList();

                                    if (curentCotract != null && options.Count() > 0)
                                    {
                                        curentCotract.Options.AddRange(options);
                                    }

                                    var hardware = productOffering.ToList().First()
                                       .Where(x => x.category == OSFProductInventoryCategory.Hardware)
                                       .Select(x => new HardwareDTO
                                       {
                                           // ActivationType = ???
                                           // BrandId = y.packageTypeId,???
                                           OsfKey = x.id,
                                       }).ToList();

                                    if (curentCotract != null && curentCotract.Hardware != null && hardware.Count() > 0)
                                    {
                                        curentCotract.Hardware.AddRange(hardware);
                                    }
                                }
                            }
                        }
                    }
                }

                return contracts;
            }

            catch (Exception e)
            {
                this.logger.LogError($"GigakombiEligibility issue: {e}");
                throw new EasyException(ErrorCodes.Container.Osf.OsfGigakombiEligibilityProblem, e);
            }
        }

        private IOsfContainer InitializeContainer(CsOrder order)
        {
            switch (order.BrandId)
            {
                case BrandKeys.Dsl:
                    return new csFixedNet().Create(null);
                case BrandKeys.Vodafone:
                case BrandKeys.VodafoneBusiness:
                    return new csMobilePostPaid().Create(null);
                case BrandKeys.Tivano:
                case BrandKeys.Dsl2:
                    return new csFixedNet().Create(null);
                case BrandKeys.Cable:
                    return new CableContractType().Create((c) =>
                    {
                        ((CableContractType)c).LegalPartnerId = LigService.GetCableLegalPartner(order);
                    });
                default:
                    throw new EasyException(ErrorCodes.Booking.InvalidLigType);
            }
        }

        /// <summary>
        /// Will create a new product for the specified containers
        /// </summary>
        /// <param name="container"></param>
        /// <returns></returns>
        private IOsfProduct InitializeProduct(IOsfContainer container) =>
            container.GetContainerType() switch
            {
                EOsfContainerType.Cable => new CableContractTypeTariff(),
                EOsfContainerType.Fixed => new FixedNetContractTypeTariff(),
                EOsfContainerType.Mobile => new MobileContractTypeTariff(),
                _ => throw new EasyException(ErrorCodes.Internal.UnknownError)
            };

        private IOsfHardware InitializeHardware(IOsfContainer container) =>
            container.GetContainerType() switch
            {
                EOsfContainerType.Cable => new MobileContractTypeHardware(),
                EOsfContainerType.Fixed => new MobileContractTypeHardware(),
                EOsfContainerType.Mobile => new MobileContractTypeHardware(),
                _ => throw new EasyException(ErrorCodes.Internal.UnknownError)
            };

        private object InitializeBandwidth(IOsfContainer container) =>
           container.GetContainerType() switch
           {
               // EOsfContainerType.Cable => new MobileContractTypeHardware(),
               // EOsfContainerType.Fixed => new MobileContractTypeHardware(),
               EOsfContainerType.Mobile => new MobileProductTypeBandwidth(),
               _ => throw new EasyException(ErrorCodes.Internal.UnknownError)
           };

        private IOsfOption InitializeOption(IOsfContainer container) =>
            container.GetContainerType() switch
            {
                EOsfContainerType.Cable => new CableProductType(),
                EOsfContainerType.Mobile => new MobileProductType(),
                EOsfContainerType.Fixed => new FixedNetProductType(),
                _ => throw new EasyException(ErrorCodes.Internal.UnknownError)
            };

        private async Task Process(IOsfContainer container, CsOrder order)
        {
            var indexProduct = 0;

            var csOrder = container.GetOrder();

            foreach (var product in this.basket.Where(x => x.Key == order.Id).Select(x => x.Value))
            {
                var csProduct = this.InitializeProduct(container);

                string productKey = string.Empty;

                if (container.GetContainerType() == EOsfContainerType.Mobile)
                {
                    productKey = product.OsfKey + product.Hardware[0].OsfKey;
                    await csProduct.ApplyPcat(indexProduct, csOrder, productKey, this.pcatService, 0, order, false, container, ContractSummaryService.containerCache);
                }
                else
                {
                    productKey = product.OsfKey;
                    await csProduct.ApplyPcat(indexProduct, csOrder, product, this.pcatService, 0, order, false, container, ContractSummaryService.containerCache);
                }

                var csHardware = await this.TryAddHardware(indexProduct, container, order, product, csOrder, csProduct);

                this.ApplySelection(container.GetContainerType(), product, product.Options);

                csOrder.AddProduct(csProduct);

                // 2022-03-25 sm
                if (container.GetContainerType() == EOsfContainerType.Mobile && order.ActivationType == EActivationType.updateContract)
                {
                    new OptionMapper().Apply(order, ContractSummaryService.containerCache, product);
                }

                if (product.Options != null)
                {
                    foreach (var option in product.Options)
                    {
                        // 2022-11-23 sm check if aready added to order https://lightds.atlassian.net/jira/software/projects/EO/boards/31?selectedIssue=EO-2100
                        if (csProduct.GetOptions() != null && csProduct.GetOptions().Where(x => x.TechType == option.OsfKey).Count() > 0)
                        {
                            continue;
                        }

                        var csOption = this.InitializeOption(container);

                        await csOption.ApplyPcat(indexProduct, csOrder, option, this.pcatService, csProduct.MinimumRuntime.Runtime, order, true, container);

                        if (csOption.Key != null)
                        {
                            if (this.ApplyOptionMap(csOrder, product.OsfKey, option.OsfKey, csOption))
                            {
                                csProduct.AddOption(csOption);
                            }
                        }
                    }
                }

                foreach (var h in csHardware)
                {
                    csOrder.AddHardware(h);
                }

                await this.ApplyMaps(product, order, container, csOrder, csProduct);

                if (csHardware != null)
                {
                    foreach (var h in csHardware)
                    {
                        if (h != null && h.PriceInfo != null && order.ActivationType == EActivationType.vvlMitVfHardware)
                        {
                            h.PriceInfo.SlidingPrice = null;
                        }
                    }
                }

                indexProduct++;
            }

            // 2024-11-06 sm: moved outside the loop - was before if (csHardware != null)
            this.Calculate(csOrder);

            this.ApplyOrderTotals(csOrder);

            XmlSerializer xmlserializer = new XmlSerializer(container.GetType()); // keep for testing

            StringBuilder sb = new StringBuilder();
            using XmlWriter writer = XmlWriter.Create(sb);
            xmlserializer.Serialize(writer, container);
            writer.Close();

            string test = sb.ToString();
        }

        private async Task<List<IOsfHardware>> TryAddHardware(
            int indexProduct,
            IOsfContainer container,
            CsOrder order,
            ProductDTO product,
            IOsfOrder csOrder,
            IOsfProduct csProduct)
        {
            var res = new List<IOsfHardware>();

            if (product.Hardware != null)
            {
                foreach (var h in product.Hardware)
                {
                    var csHardware = this.InitializeHardware(container);

                    // v.g. 20230502 the case was tv-connect-kv9 this product has no HW in general and can be booked without it
                    if (container.GetContainerType() == EOsfContainerType.Cable && product.Hardware.Count == 0)
                    {
                        return res;
                    }

                    if ((container.GetContainerType() == EOsfContainerType.Mobile && order.ActivationType == EActivationType.vvlMitVfHardware)
                        || (container.GetContainerType() == EOsfContainerType.Mobile && order.ActivationType == EActivationType.actDefault && order.Articles != null && order.Articles.Count > 0))
                    {
                        if (order.Articles == null || order.Articles.Count == 0)
                        {
                            throw new EasyException(ErrorCodes.Container.Osf.OsfArticleMissing);
                        }

                        var article = order.Articles.First();

                        var hwKey = string.Empty;

                        for (int i = 0; i < 8 - article.Id.Length; i++)
                        {
                            hwKey += "0";
                        }

                        hwKey += article.Id;

                        // 2024-02-05 at passed cache instead of null in ApplyCat
                        await csHardware.ApplyPcat(indexProduct, csOrder, "S" + hwKey, this.pcatService, csProduct.MinimumRuntime.Runtime, null, false, container);

                        csHardware.PriceInfo.Type = EPriceType.OneTime;
                        csHardware.PriceInfo.OneTimeTotalIncTax = decimal.Parse(article.NetoPrice) * 1.19M / 100;
                        csHardware.PriceInfo.SkipFurtherPriceing = true;
                    }
                    else if (container.GetContainerType() != EOsfContainerType.Mobile)
                    {
                        // 2022-11-23 sm try add virtual https://lightds.atlassian.net/browse/EO-2081
                        if (product.Hardware.Count == 0 && order.ActivationType == EActivationType.bookService)
                        {
                            var hw = this.basketService.SearchCustomer(order.Selection.Children[0].Children[0].Id);

                            product.Hardware.Add(new HardwareDTO()
                            {
                                Id = hw.Id,
                                OsfKey = hw.OsfKey
                            });
                        }

                        if (csProduct.MinimumRuntime == null)
                        {
                            throw new EasyException(ErrorCodes.Container.Osf.OsfMinRunitimeMissingInPCAT);
                        }

                        await csHardware.ApplyPcat(indexProduct, csOrder, h, this.pcatService, csProduct.MinimumRuntime.Runtime, null, false, null, ContractSummaryService.containerCache);
                    }
                    else
                    {
                        csHardware = null;
                    }

                    if (csHardware != null)
                    {
                        res.Add(csHardware);
                    }
                }
            }

            return res;
        }

        /// <summary>
        /// Will apply all mappings to the current configuration
        /// </summary>
        /// <param name="product"></param>
        /// <param name="order"></param>
        /// <param name="container"></param>
        /// <param name="csOrder"></param>
        /// <param name="csProduct"></param>
        /// <returns></returns>
        private async Task ApplyMaps(
            ProductDTO product,
            CsOrder order,
            IOsfContainer container,
            IOsfOrder csOrder,
            IOsfProduct csProduct)
        {
            var cm = new ConditionMapper(this.basketService, order, ContractSummaryService.containerCache.Maps);

            var mapsL1 = ContractSummaryService.containerCache.Maps
                .Where(x => x.ContractSummaryType != EOsfContractSummaryType.ApplyPeriodShiftFromSource && !cm.MapsWithConditions.Contains(x.Id))
                .ToList();

            foreach (var m in mapsL1)
            {
                await this.ApplyMap(m, product, order, container, csOrder, csProduct);
            }

            var mapsL2 = ContractSummaryService.containerCache.Maps
                .Where(x => x.ContractSummaryType == EOsfContractSummaryType.ApplyPeriodShiftFromSource && !cm.MapsWithConditions.Contains(x.Id))
                .ToList();

            foreach (var m in mapsL2)
            {
                if (m.ContractSummaryType == EOsfContractSummaryType.ApplyPeriodShiftFromSource)
                {
                    this.ApplyShift(csOrder, csProduct.Key, m);
                }
            }

            // apply the conditional maps afterwards
            cm.Run((m) =>
            {
                this.ApplyMap(m, product, order, container, csOrder, csProduct).Wait();
            });
        }

        private bool ApplyOptionMap(
            IOsfOrder order,
            string targetId,
            string sourceId,
            IOsfOption option)
        {
            if (ContractSummaryService.containerCache.Maps == null)
            {
                throw new EasyException(ErrorCodes.Container.Osf.OsfMapsNull);
            }

            var map = ContractSummaryService.containerCache.Maps.Where(x => x.TargetId == targetId && x.SourceId == sourceId).FirstOrDefault();

            if (map == null)
            {
                return true;
            }

            if (map.ContractSummaryType == Easy.Domain.Data.EOsfContractSummaryType.Fee)
            {
                this.result.DebugInformation.Add($"Option({sourceId}) as fee");

                order.AddFee(new OsfFee()
                {
                    Name = option.Name,

                    Price = (decimal)option.PriceInfo.OneTimeTotalIncTax
                });

                return false;
            }

            return true;
        }

        async Task ApplyMap(
            OsfPropertyMap m,
            ProductDTO product,
            CsOrder order,
            IOsfContainer container,
            IOsfOrder csOrder,
            IOsfProduct csProduct)
        {
            try
            {
                System.Diagnostics.Trace.WriteLine(m.SourceId + "=>" + m.ContractSummaryType.ToString() + "=>" + m.TargetId);

                if (m.ContractSummaryType == EOsfContractSummaryType.SetPrice)
                {
                    this.ApplyPrice(csOrder, csProduct.Key, m);
                }
                else if (m.ContractSummaryType == EOsfContractSummaryType.AddOptionToBasketIfTargetInBasket)
                {
                    await this.AddOptionToTarget(container, csOrder, csProduct, m);
                }
                else if (m.ContractSummaryType == EOsfContractSummaryType.RemoveAnyItem)
                {
                    if (m.SourceId != null)
                    {
                        csOrder.Remove(m.SourceId.Split(Defaults.DefaultListSeparator[0]));
                    }
                }
                else if (m.ContractSummaryType == EOsfContractSummaryType.ConditionalOption)
                {
                    int count = 1;

                    if (m.ConfigType.HasFlag(EConfigType.OptionMultiplicator) && order.Sim != null && order.Sim.Count() > 1)
                    {
                        count = order.Sim.Count();
                    }

                    while (count > 0)
                    {
                        await this.AddConditionalOption(container, csOrder, csProduct, m);
                        count--;
                    }
                }
                else if (m.ContractSummaryType == EOsfContractSummaryType.Bandwidth) // this does not apply to VF mobile  where this element is part of the product call
                {
                    this.ApplyBandwidth(container, csOrder, csProduct.Key, m);
                }
                else if (m.ContractSummaryType == EOsfContractSummaryType.Fee
                    || m.ContractSummaryType == EOsfContractSummaryType.ConditionalFee)

                // 2023-01-31 sm disabled
                // || m.ContractSummaryType == EOsfContractSummaryType.FeeForcedOneNumber)
                {
                    // 2021-12-04 sm only for BNT
                    // 2021-12-09 sm added for partnerCard
                    // 2022-05-11 sm multisimbooking added
                    if (order.ActivationType == EActivationType.actDefault
                        || order.ActivationType == EActivationType.portDefault
                        || order.ActivationType == EActivationType.partnerCard
                        || order.ActivationType == EActivationType.partnerCardPortation
                        || order.ActivationType == EActivationType.multiSimBooking)
                    {
                        this.ApplyFee(container.GetContainerType(), order, csOrder, csProduct.Key, m);
                    }
                }
                else if (m.ContractSummaryType == EOsfContractSummaryType.Discount
                    || m.ContractSummaryType == EOsfContractSummaryType.DiscountAsOption
                    || m.ContractSummaryType == EOsfContractSummaryType.DiscountAsDiscount)
                {
                    this.ApplyDiscount(container, csOrder, csProduct.Key, m, ContractSummaryService.containerCache.Maps, null);
                }
                else if (m.ContractSummaryType == EOsfContractSummaryType.DiscountToHardware)
                {
                    this.ApplyDiscount(container, csOrder, csProduct.Key, m, ContractSummaryService.containerCache.Maps, null);
                }
                else if (m.ContractSummaryType == EOsfContractSummaryType.DiscountDynamicOptionSelected
                    || m.ContractSummaryType == EOsfContractSummaryType.DiscountDynamicOptionSelectedLeaveAsOption

                    // || m.ContractSummaryType == EOsfContractSummaryType.SmartTechIsBookedSkipDiscount
                    || m.ContractSummaryType == EOsfContractSummaryType.GoodyAsDiscount)
                {
                    // 2023-01-31 sm disabled both below
                    // 2022-05-12 sm fix no rabat on vvl
                    // if (m.ContractSummaryType == EOsfContractSummaryType.SmartTechIsBookedSkipDiscount && order.ActivationType != EActivationType.multiSimBooking)
                    // {
                    //    return;
                    // }

                    // if (order.ActivationType == EActivationType.multiSimBooking)
                    // {
                    //    if (m.ContractSummaryType == EOsfContractSummaryType.SmartTechIsBookedSkipDiscount && order.DynamicObject != null && order.DynamicObject == false)
                    //    {
                    //        return;
                    //    }
                    // }
                    bool inOptions = product.Options != null && product.Options.Select(x => x.OsfKey).ToList().Contains(m.SourceId);

                    if (m.TargetId != "KONENUMBERrc1_5")
                    {
                        if ((m.ContractSummaryType == EOsfContractSummaryType.DiscountDynamicOptionSelected || m.ContractSummaryType == EOsfContractSummaryType.DiscountDynamicOptionSelectedLeaveAsOption)
                        && !inOptions) // s.m. not in the options list and type needs to be selected
                        {
                            return;
                        }
                    }

                    this.ApplyDiscount(container, csOrder, csProduct.Key, m, ContractSummaryService.containerCache.Maps, product);
                }
            }
            catch (Exception e)
            {
                this.logger.LogError(e.ToDetailedString());

                throw new EasyException(ErrorCodes.Container.Osf.OsfPropertyMapFailed, m.SourceId + "=>" + m.ContractSummaryType.ToString() + "=>" + m.TargetId + "------>");
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="target">Temp array of maps</param>
        /// <param name="selection">OsfKeys to be checked</param>
        /// <returns></returns>
        private List<OsfPropertyMap> FilterMaps(
            List<OsfPropertyMap> target,
            List<string> selection)
        {
            if (target == null)
            {
                target = new List<OsfPropertyMap>();
            }

            foreach (var cur in selection)
            {
                var all = ContractSummaryService.containerCache.Maps.Where(x => (x.SourceId == cur || x.TargetId == cur) && !target.Select(x => x.Id).Contains(x.Id)).ToList();

                target.AddRange(all);

                foreach (var a in all)
                {
                    this.FilterMaps(target, new List<string>() { cur == a.TargetId ? a.SourceId : a.TargetId });
                }
            }

            // 2023-01-31 sm disabled
            // 2022-05-11 sm for the top level add addtional maps which do not belong to any element
            // if (main)
            // {
            //    target.AddRange(ContractSummaryService.containerCache.Maps.Where(x => x.ContractSummaryType == EOsfContractSummaryType.FeeForcedOneNumber).ToList());
            // }
            return target;
        }

        /// <summary>
        /// Filters maps which are applicable to the product and its hw and options
        /// </summary>
        /// <param name="parent"></param>
        /// <returns></returns>
        private List<OsfPropertyMap> FilterMapsError(ProductDTO parent, string brand)
        {
            // return ContractSummaryService.containerCache.Maps;
            var dynamickeys = new Tuple<string, string>("dynamic", "d");

            Func<List<OsfPropertyMap>, List<OsfPropertyMap>> fseekTarget = null;
            fseekTarget = x =>
                ContractSummaryService.containerCache.Maps
                    .Where(pc => pc.TargetId == x.First().SourceId)
                    .ToList();

            Func<List<OsfPropertyMap>, List<OsfPropertyMap>> frecur = null;
            frecur = (x) =>
            {
                var mnp = new List<OsfPropertyMap>();

                while (x.Count != 0)
                {
                    x = fseekTarget(x);
                    if (x.Count() == 0)
                    {
                        return mnp;
                    }

                    mnp.AddRange(x);
                }

                return mnp;
            };

            var listP = new List<ProductDTO>();
            listP.Add(parent);

            if (brand == BrandKeys.Vodafone) // for hardware and product together in osfPropertyMaps
            {
                var keyPH = parent.OsfKey + parent.Hardware.First().OsfKey;
                listP.First().OsfKey = keyPH;
                var j = (from m in ContractSummaryService.containerCache.Maps
                         join p in listP on m.TargetId equals p.OsfKey into g_p
                         from result_p in g_p.DefaultIfEmpty()
                         join o in parent.Options on m.TargetId equals o.OsfKey into g_o
                         from result_o in g_o.DefaultIfEmpty()
                         join oo in parent.Options on m.SourceId equals oo.OsfKey into g_oo // for dynamic joins on product
                         from result_oo in g_oo.DefaultIfEmpty()
                         where
                          (m.TargetId != null || m.SourceId != null)
                          &&
                          (result_p != null || result_o != null || result_oo != null)
                         select new
                         {
                             maps = m,
                             Pr = result_p != null ? frecur(new List<OsfPropertyMap>() { m }) : null,
                             OpTarget = result_o != null ? frecur(new List<OsfPropertyMap>() { m }) : null,
                             OpSource = result_oo
                         })
                         .ToList();

                // here logic for dynamic  /source+target option + product/hardware -> KKK*d/KMLOH5
                var dynamicProduct = j.Where(x => x.OpSource != null && x.maps.TargetId.Contains(dynamickeys.Item2))
                .Select(c =>
                {
                    c.maps.TargetId = c.maps.SourceId + c.maps.TargetId;
                    c.maps.SourceId = j.Where(x => x.Pr != null).Select(x => x.maps.TargetId).FirstOrDefault();
                    return c;
                }).ToList();
                var maps = j.Select(s => s.maps).ToList();
                var opTarget_DtoRecursive = j.Where(x => x.OpTarget != null).SelectMany(s => s.OpTarget).ToList();
                var opTarget_ProductRecursive = j.Where(x => x.Pr != null).SelectMany(s => s.Pr).ToList();
                maps.AddRange(opTarget_DtoRecursive);
                maps.AddRange(opTarget_ProductRecursive);
                return maps;
            }
            else
            {
                var j = (from m in ContractSummaryService.containerCache.Maps
                         join p in listP on m.TargetId equals p.OsfKey into g_p
                         from result_p in g_p.DefaultIfEmpty()
                         join h in parent.Hardware on m.TargetId equals h.OsfKey into g_h
                         from result_h in g_h.DefaultIfEmpty()
                         join o in parent.Options on m.TargetId equals o.OsfKey into g_o
                         from result_o in g_o.DefaultIfEmpty()
                         join oo in parent.Options on m.SourceId equals oo.OsfKey into g_oo // for dynamic joins on product
                         from result_oo in g_oo.DefaultIfEmpty()
                         where
                         (m.TargetId != null || m.SourceId != null)
                         &&
                         (result_p != null || result_h != null || result_o != null || result_oo != null)
                         select new
                         {
                             maps = m,
                             Pr = result_p != null ? frecur(new List<OsfPropertyMap>() { m }) : null,
                             OpPrTarget = result_o != null ? frecur(new List<OsfPropertyMap>() { m }) : null,
                             OpPrSource = result_oo,
                             Hw = result_h,
                         })
                        .ToList();

                // dynamic option over product
                var dynamicProduct = j.Where(x => x.OpPrSource != null && x.maps.TargetId.Contains(dynamickeys.Item2))
                    .Select(c =>
                    {
                        c.maps.TargetId = c.maps.SourceId + c.maps.TargetId;
                        c.maps.SourceId = j.Where(x => x.Pr != null).Select(x => x.maps.TargetId).FirstOrDefault();
                        return c;
                    }).ToList();

                var maps = j.Select(s => s.maps).ToList();
                var opPrTarget_DtoRecursive = j.Where(x => x.OpPrTarget != null).SelectMany(s => s.OpPrTarget).ToList();
                var opPrTarget_ProductRecursive = j.Where(x => x.Pr != null).SelectMany(s => s.Pr).ToList();
                maps.AddRange(opPrTarget_DtoRecursive);
                maps.AddRange(opPrTarget_ProductRecursive);
                return maps;
            }
        }

        /// <summary>
        /// Will move all child options to the product main options array
        /// </summary>
        /// <param name="type"></param>
        /// <param name="product"></param>
        /// <param name="options"></param>
        private void ApplySelection(
            EOsfContainerType type,
            ProductDTO product,
            IEnumerable<OptionDTO> options)
        {
            if (type != EOsfContainerType.Cable)
            {
                return;
            }

            if (options != null && options.Count() > 0)
            {
                for (int i = 0; i < options.Count(); i++)
                {
                    var o = options.ElementAt(i);

                    if (!product.Options.Select(x => x.Id).ToList().Contains(o.Id))
                    {
                        product.Options.Add(new OptionDTO()
                        {
                            Id = o.Id,
                            OsfKey = o.OsfKey,
                            BrandId = o.BrandId
                        });
                    }

                    if (o.Children != null && o.Children.Count() > 0)
                    {
                        this.ApplySelection(type, product, o.Children);
                    }
                }
            }
        }

        private void Calculate(IOsfOrder order, object entry = null)
        {
            if (entry == null)
            {
                order.Totals = new PriceInfoType();

                // 2021-12-02 sm maybe an issue
                order.Prices = new PriceArray(order.GetProducts().ToList()[0].MinimumRuntime.Runtime);

                entry = order;
            }

            // 2021-12-13 sm clean techtype from virtual id's
            if (entry != null)
            {
                var tt = entry as IOsfTechType;

                if (tt != null)
                {
                    tt.TechType = tt.TechType.ApplyVirtual();
                }
            }

            PropertyInfo[] properties = entry.GetType().GetProperties();

            foreach (PropertyInfo property in properties)
            {
                try
                {
                    // System.Diagnostics.Trace.WriteLine("Current:" + property.Name);
                    var current = property.GetValue(entry);

                    if (current != null)
                    {
                        if (property.PropertyType.GetInterface(typeof(IEnumerable<>).FullName) != null)
                        {
                            var all = current as object[];

                            if (all != null)
                            {
                                for (int i = 0; i < all.Length; i++)
                                {
                                    if (all[i] is IOsfWithPrice)
                                    {
                                        this.CalculateObject(order, all[i] as IOsfWithPrice);

                                        this.Calculate(order, all[i]);
                                    }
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
                catch (Exception e)
                {
                    System.Diagnostics.Trace.WriteLine(e);
                }
            }
        }

        private void CalculateObject(IOsfOrder order, IOsfWithPrice source)
        {
            if (source is IOsfTariff && source is IOsfProduct)
            {
                this.ApplySlidingPrices(source.PriceInfo, source.PricesOriginal);
            }
            else
            {
                this.ApplySlidingPrices(source.PriceInfo, source.Prices);
            }
        }

        private async Task AddOptionToTarget(
            IOsfContainer container,
            IOsfOrder order,
            IOsfProduct product,
            OsfPropertyMap map)
        {
            IOsfWithPrice inBasket = null;
            var source = this.pcatService.GetProductAsync(map.SourceId).Result;
            var target = map.TargetId == null ? null : this.pcatService.GetProductAsync(map.TargetId).Result;

            // 2023-01-31 sm workarround for conditional
            if (target == null && map.ContractSummaryType == EOsfContractSummaryType.ConditionalOption)
            {
                target = this.pcatService.GetProductAsync(product.Key).Result;
            }

            // 2021-12-13 sm if virtual then use the virtualId to find
            if (map.TargetId != null && map.TargetId.IndexOf("!") > 0)
            {
                inBasket = order.Find(product.Key, map.TargetId);
            }
            else if (target != null)
            {
                inBasket = order.Find(product.Key, target.Sku);
            }

            // 2022-04-01 sm check if source already in basket, since some of the services come from IB
            var inBasketSource = order.Find(product.Key, map.SourceId);
            if (inBasketSource != null)
            {
                return;
            }

            var csOption = this.InitializeOption(container);

            if (inBasket != null)
            {
                var option = new OptionDTO()
                {
                    OsfKey = map.SourceId,
                    PriceType = map.PriceType
                };

                await csOption.ApplyPcat(0, order, option, this.pcatService, product.MinimumRuntime.Runtime, null, true, container);

                product.AddOption(csOption);

                this.result.DebugInformation.Add($"AddOptionToTarget {map.SourceId} to {map.TargetId}");
            }
        }

        private async Task AddConditionalOption(
            IOsfContainer container,
            IOsfOrder order,
            IOsfProduct product,
            OsfPropertyMap map)
        {
            IOsfWithPrice inBasket = null;
            var source = this.pcatService.GetProductAsync(map.SourceId).Result;
            var target = map.TargetId == null ? null : this.pcatService.GetProductAsync(map.TargetId).Result;

            if (source == null)
            {
                throw new EasyException(ErrorCodes.Container.Osf.OsfSourceNotFoundInPCAT, "Missing:" + map.SourceId);
            }

            // var f = order.GetFees();

            // if (f != null && f.Count() > 0)
            // {
            //    order.RemoveFees();
            // }

            // 2023-01-31 sm conditional maps support empty target since in the condition can contain a lot of tariffs, so the current tariff becomes target
            if (target == null)
            {
                target = this.pcatService.GetProductAsync(product.Key).Result;
            }

            // if set try to find it, if not found skip the option
            if (map.TargetId != null)
            {
                inBasket = map.TargetId.IndexOf("!") > 0 ? order.Find(product.Key, map.TargetId) : order.Find(product.Key, target.Sku);

                if (inBasket != null)
                {
                    return;
                }
            }

            // 2022-04-01 sm check if source already in basket, since some of the services come from IB
            var inBasketSource = order.Find(product.Key, map.SourceId);
            if (inBasketSource != null)
            {
                return;
            }

            var csOption = this.InitializeOption(container);

            var option = new OptionDTO()
            {
                OsfKey = map.SourceId,
                PriceType = map.PriceType
            };

            if (source.Maf != 0)
            {
                option.PriceType = EPriceType.Monthly;
            }
            else
            {
                option.PriceType = EPriceType.OneTime;
            }

            // 2023-02-02 sm forced pricestypes
            if (map.PriceType != EPriceType.Undefined)
            {
                if (map.PriceType == EPriceType.Monthly)
                {
                    option.PriceType = EPriceType.Monthly;
                }
                else if (map.PriceType == EPriceType.OneTime)
                {
                    option.PriceType = EPriceType.OneTime;
                }
            }

            await csOption.ApplyPcat(0, order, option, this.pcatService, product.MinimumRuntime.Runtime, null, true, container);

            product.AddOption(csOption);

            this.result.DebugInformation.Add($"AddConditionalOption {map.SourceId} to {map.TargetId}");
        }

        private void ApplyOrderTotals(IOsfOrder target)
        {
            target.Totals = new PriceInfoType();

            var totals = this.GetTotals(target);

            var pa = PriceArray.Sum(target.GetProducts().ToList()[0].MinimumRuntime.Runtime, totals);

            this.ApplySlidingPrices(target.Totals, pa);

            target.Totals.OneTimeTotalIncTax = this.GetTotalsOneTime(target);

            return;
        }

        private List<PriceArray> GetTotals(IOsfOrder target)
        {
            List<PriceArray> pa = new List<PriceArray>();

            foreach (var p in target.GetProducts())
            {
                pa.Add(p.Prices);
                if (p.PriceInfo != null && p.PriceInfo.OneTimeTotalIncTax.HasValue && p.PriceInfo.OneTimeTotalIncTax == 0)
                {
                    p.PriceInfo.OneTimeTotalIncTax = null;
                }

                var options = p.GetOptions();

                if (options != null)
                {
                    foreach (var o in options)
                    {
                        pa.Add(o.Prices);

                        if (o.PriceInfo != null && o.PriceInfo.OneTimeTotalIncTax.HasValue && o.PriceInfo.OneTimeTotalIncTax == 0)
                        {
                            o.PriceInfo.OneTimeTotalIncTax = null;
                        }

                        // 2021-12-05 sm if the sum of all months equals 0 then remove them
                        // 2021-12-08 sm but if not explicity set to monthly
                        if (o.Prices != null && o.Prices.TotalForPeriod == 0 && o.PriceInfo.Type != EPriceType.Monthly)
                        {
                            o.PriceInfo.SlidingPrice = null;
                        }

                        // 2021-12-06 sm
                        if (o.PriceInfo != null && o.PriceInfo.OneTimeTotalIncTax == null && o.PriceInfo.SlidingPrice == null)
                        {
                            o.PriceInfo.OneTimeTotalIncTax = 0;
                        }
                    }
                }

                var hw = target.GetHardware();

                if (hw != null)
                {
                    foreach (var h in hw)
                    {
                        pa.Add(h.Prices);

                        if (h.PriceInfo != null && h.PriceInfo.OneTimeTotalIncTax.HasValue && h.PriceInfo.OneTimeTotalIncTax == 0)
                        {
                            h.PriceInfo.OneTimeTotalIncTax = null;
                        }
                    }
                }
            }

            return pa;
        }

        private decimal GetTotalsOneTime(IOsfOrder target)
        {
            decimal res = 0;

            var fees = target.GetFees();
            if (fees != null)
            {
                foreach (var f in fees)
                {
                    res += f.Price;
                }
            }

            foreach (var p in target.GetProducts())
            {
                res += p.PriceInfo.OneTimeTotalIncTax.HasValue ? p.PriceInfo.OneTimeTotalIncTax.Value : 0;

                var options = p.GetOptions();

                if (options != null)
                {
                    foreach (var o in options)
                    {
                        res += o.PriceInfo.OneTimeTotalIncTax.HasValue ? o.PriceInfo.OneTimeTotalIncTax.Value : 0;
                    }
                }

                var discounts = target.GetDiscounts();

                if (discounts != null)
                {
                    foreach (var d in discounts)
                    {
                        res += d.PriceInfo.OneTimeTotalIncTax.HasValue ? d.PriceInfo.OneTimeTotalIncTax.Value : 0;
                    }
                }

                var hw = target.GetHardware();

                if (hw != null)
                {
                    foreach (var h in hw)
                    {
                        res += h.PriceInfo.OneTimeTotalIncTax.HasValue ? h.PriceInfo.OneTimeTotalIncTax.Value : 0;
                    }
                }
            }

            return res;
        }

        private void ApplySlidingPrices(PriceInfoType price, PriceArray items)
        {
            if (price == null)
            {
                price = new PriceInfoType();
            }

            if (items == null)
            {
                return;
            }

            // prices is calculated over virtual discounts-options so dont touch it
            if (price.SkipFurtherPriceing)
            {
                return;
            }

            decimal prev = decimal.MinValue;
            decimal cur;
            int startMonth = 0;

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

        private void ApplyShift(
            IOsfOrder order,
            string productKey,
            OsfPropertyMap map)
        {
            var target = order.Find(productKey, map.TargetId);
            var source = order.Find(productKey, map.SourceId);

            if (target == null || source == null)
            {
                return;
            }

            var shifting = source.Prices.GetMonthShifting();

            if (shifting > 0)
            {
                for (int i = 0; i < shifting; i++)
                {
                    target.Prices.Values[i] = 0;
                }
            }
        }

        private void ApplyPrice(
            IOsfOrder order,
            string productKey,
            OsfPropertyMap map)
        {
            var target = order.Find(productKey, map.TargetId);

            // tyarget not found - probably not booked at all
            if (target == null)
            {
                return;
            }

            var source = this.pcatService.GetProductAsync(map.SourceId).Result;
            if (source == null)
            {
                return;
            }

            for (int i = 0; i < source.DiscountPeriodAmount; i++)
            {
                target.Prices.Values[i] += source.Maf;
            }

            this.result.DebugInformation.Add($"Apply price change from {map.SourceId} to {map.TargetId} = {source.Maf}");
        }

        private void ApplyBandwidth(
            IOsfContainer container,
            IOsfOrder order,
            string productKey,
            OsfPropertyMap map)
        {
            var target = order.Find(productKey, map.TargetId);

            if (target != null)
            {
                var source = this.pcatService.GetProductAsync(map.SourceId).Result;

                if (target is IOsfBandwidth)
                {
                    var i = target as IOsfBandwidth;

                    if (container.GetContainerType() == EOsfContainerType.Mobile)
                    {
                        i.SetBandwidth(new OsfBandWidth()
                        {
                            UpMax = Math.Round(source.BandwidthUpMax, 2),
                            DownMax = Math.Round(source.BandwidthDownMax, 2),
                            Unit = (BandwidthUnitType)Enum.Parse(typeof(BandwidthUnitType), source.BandwidthUnit),
                            ThrottleUpMax = Math.Round(source.ThrottleUpMax, 2), // source.BandwidthUpMax,
                            ThrottleDownMax = Math.Round(source.ThrottleDownMax, 2),
                            ThrottleUnit = (BandwidthUnitType)Enum.Parse(typeof(BandwidthUnitType), source.ThrottleUnit)
                        });
                    }
                    else
                    {
                        i.SetBandwidth(new OsfBandWidth()
                        {
                            UpMin = Math.Round(source.BandwidthUpMin, 2),
                            UpMax = Math.Round(source.BandwidthUpMax, 2),
                            UpAvg = Math.Round(source.BandwidthUpAvg, 2),
                            DownMin = Math.Round(source.BandwidthDownMin, 2),
                            DownMax = Math.Round(source.BandwidthDownMax, 2),
                            DownAvg = Math.Round(source.BandwidthDownAvg, 2),
                            Unit = this.ParseBandwidth(source.BandwidthUnit),
                            ThrottleUnit = this.ParseBandwidth(source.ThrottleUnit)
                        });
                    }
                }
            }
        }

        private BandwidthUnitType ParseBandwidth(string input)
        {
            if (!string.IsNullOrEmpty(input))
            {
                if (input.ToLower() == "mbit/s")
                {
                    return BandwidthUnitType.Mbits;
                }
                else if (input.ToLower() == "gbit/s")
                {
                    return BandwidthUnitType.Gbits;
                }
            }

            return BandwidthUnitType.kbits;
        }

        private void ApplyFee(
            EOsfContainerType type,
            CsOrder order,
            IOsfOrder osfOrder,
            string productKey,
            OsfPropertyMap map)
        {
            OsfFee fee = null;

            var source = this.pcatService.GetProductAsync(map.SourceId).Result;

            // 2023-01-31 sm FeeForcedOneNumber removed
            /*
            if (false && type == EOsfContainerType.Mobile) // && map.ContractSummaryType == EOsfContractSummaryType.FeeForcedOneNumber)
            {
                if (map.TargetId != null && map.TargetId.Split(Defaults.DefaultListSeparator[0]).Select(x => int.Parse(x)).ToList().Contains((int)order.ActivationType))
                {
                    var f = osfOrder.GetFees();

                    if (f != null && f.Count() > 0)
                    {
                        osfOrder.RemoveFees();
                    }

                    fee = new OsfFee()
                    {
                        TechType = source.Sku,
                        Name = source.Name,
                        Price = source.Price
                    };
                }
            }
            */

            var target = osfOrder.Find(productKey, map.TargetId);

            // 2023-01-31 sm conditional fee -> so add it to the tariff itself
            if (target == null && map.ContractSummaryType == EOsfContractSummaryType.ConditionalFee)
            {
                target = osfOrder.Find(productKey, productKey);
            }

            if (target != null)
            {
                fee = new OsfFee()
                {
                    TechType = source.Sku,
                    Name = source.Name,
                    Price = source.Price
                };
            }

            if (fee != null)
            {
                osfOrder.AddFee(fee);

                this.result.DebugInformation.Add($"Fee applied {map.SourceId} -> {map.TargetId} with value {source.Price}");
            }
        }

        public void AddHardwareOption(
            IOsfContainer container,
            IOsfOrder order,
            string productKey,
            OsfPropertyMap map)
        {
        }

        private void ApplyDiscount(
            IOsfContainer container,
            IOsfOrder order,
            string productKey,
            OsfPropertyMap map,
            HashSet<OsfPropertyMap> hardwareMaps,
            ProductDTO product)
        {
            Domain.PCat.Product sourcePcat, targetPcat;

            var target = order.Find(productKey, map.TargetId);

            if (map.ContractSummaryType == EOsfContractSummaryType.DiscountDynamicOptionSelected
                || map.ContractSummaryType == EOsfContractSummaryType.DiscountDynamicOptionSelectedLeaveAsOption)
            {
                string dyamaicKey = $"{map.SourceId}{map.TargetId}{productKey}";

                sourcePcat = this.pcatService.GetProductAsync(dyamaicKey).Result;

                target = order.Find(productKey, productKey);

                targetPcat = this.pcatService.GetProductAsync(productKey).Result;

                // remove the option from the list, its now available as disscount
                var p = order.Find(productKey, productKey) as IOsfProduct;
                p.RemoveOption(map.SourceId);

                // try to find an hardware related to it
                if (hardwareMaps != null && product != null)
                {
                    var hw = hardwareMaps.Where(x => x.TargetId == map.SourceId && x.ContractSummaryType == EOsfContractSummaryType.HardwareNonDiscount).FirstOrDefault();
                    if (hw != null)
                    {
                        var prod = order.GetProducts().ToList();
                        var pcat = this.pcatService.GetProductAsync(hw.SourceId).Result;
                        var epm = ContractSummaryService.containerCache.Hardware
                            .Where(x => HardwareCacheHelper.GetHardwareCacheId(x) == product.Hardware[0].Id)
                            .FirstOrDefault();

                        if (pcat != null && prod.Count() > 0)
                        {
                            var option = this.InitializeOption(container);

                            option.Name = pcat.DisplayNameCommunication;
                            option.TechType = dyamaicKey;
                            option.Prices = new PriceArray(prod[0].MinimumRuntime.Runtime);

                            if (pcat.SlidingCalculator.IsNumeric() && epm != null)
                            {
                                for (int i = 0; i < int.Parse(pcat.SlidingCalculator); i++)
                                {
                                    option.Prices.Values[i] = ((decimal)epm.Hardware.MonthlyFee.Price) / 100;
                                }
                            }

                            option.PriceInfo = new PriceInfoType()
                            {
                                Type = EPriceType.Monthly
                            };

                            prod[0].AddOption(option);
                        }
                    }
                }
            }
            else if (map.ContractSummaryType == EOsfContractSummaryType.DiscountToHardware)
            {
                var prod = order.GetProducts().ToList();

                sourcePcat = this.pcatService.GetProductAsync(map.SourceId).Result;

                targetPcat = this.pcatService.GetProductAsync(map.TargetId).Result;

                if (sourcePcat != null && targetPcat != null)
                {
                    var hw = order.GetHardware();

                    if (hw != null)
                    {
                        var hardware = hw
                            .Where(x => x.TechType == map.TargetId)
                            .FirstOrDefault();

                        if (hardware != null)
                        {
                            var option = this.InitializeOption(container);

                            option.Name = sourcePcat.DisplayNameCommunication;
                            option.TechType = map.SourceId;
                            option.Prices = new PriceArray(prod[0].MinimumRuntime.Runtime);

                            if (sourcePcat.SlidingCalculator != null && sourcePcat.SlidingCalculator.IsNumeric())
                            {
                                for (int i = 0; i < int.Parse(sourcePcat.SlidingCalculator); i++)
                                {
                                    option.Prices.Values[i] = ((decimal)sourcePcat.Maf) / 100;
                                }
                            }
                            else
                            {
                                for (int i = 0; i < sourcePcat.DiscountPeriodAmount; i++)
                                {
                                    option.Prices.Values[i] = (decimal)sourcePcat.Maf;
                                }
                            }

                            option.PriceInfo = new PriceInfoType()
                            {
                                Type = EPriceType.Monthly
                            };

                            prod[0].AddOption(option);
                        }
                    }
                }
            }
            else
            {
                sourcePcat = this.pcatService.GetProductAsync(map.SourceId).Result;

                targetPcat = this.pcatService.GetProductAsync(map.TargetId).Result;
            }

            if (target != null)
            {
                if (sourcePcat != null)
                {
                    new DiscountMapper(this.result, container.GetContainerType()).Apply(map, order, target, targetPcat, sourcePcat);
                }
            }

            this.result.DebugInformation.Add($"Apply discount change from {map.SourceId} to {map.TargetId}");
        }
    }

    public class OptionMapper
    {
        public void Apply(
            CsOrder order,
            ContainerCache cache,
            ProductDTO product)
        {
            if (product.Options == null || product.Options.Count == 0)
            {
                return;
            }

            var all = cache.Maps.Where(x => x.ContractSummaryType == EOsfContractSummaryType.ExistingCustomerGigaKombi).ToList();

            foreach (var m in all)
            {
                var options = product.Options.Where(x => x.OsfKey.StartsWith(m.SourceId)).ToList();

                // this rule applies only for a single option
                if (options.Count > 1)
                {
                    var first = options.First();

                    product.Options = product.Options.Where(x => !x.OsfKey.StartsWith(m.SourceId)).ToList();

                    product.Options.Add(first);

                    options = product.Options.Where(x => x.OsfKey.StartsWith(m.SourceId)).ToList();
                }

                if (options.Count == 1)
                {
                    var o = options.First();

                    var applicable = cache.OptionMaps
                        .Where(x => x.ProductKey == product.Id && x.HardwareKey == product.Hardware[0].Id && x.OptionOsfKey != null && x.OptionOsfKey.StartsWith(m.SourceId))
                        .FirstOrDefault();

                    // found => so add the applicable id
                    if (applicable != null)
                    {
                        o.Id = applicable.OptionOsfKey;
                        o.OsfKey = applicable.OptionOsfKey;
                    }
                    else
                    {
                        // remove it
                        if (!order.InCurrent)
                        {
                            product.Options = product.Options.Where(x => !x.OsfKey.StartsWith(m.SourceId)).ToList();
                        }
                    }
                }
            }
        }
    }

    public class DiscountMapper
    {
        private EOsfContainerType type;

        private int period;

        private decimal value;

        private ContractSummaryModel model;

        private bool isPercent;
        private bool isSliding;

        public DiscountMapper(
            ContractSummaryModel model,
            EOsfContainerType type)
        {
            this.model = model;
            this.type = type;
        }

        private void Prepare(
            Domain.PCat.Product target,
            Domain.PCat.Product source,
            OsfPropertyMap map)
        {
            if (source == null)
            {
                return;
            }

            if (!string.IsNullOrEmpty(source.SlidingCalculator))
            {
                if (!source.SlidingCalculator.ToString().IsNumeric())
                {
                    throw new EasyException(
                        ErrorCodes.Container.Osf.OsfPcatValue,
                        string.Format("SlidingCalculator not nummeric:=>{0}", source.SlidingCalculator.ToString()));
                }

                this.period = int.Parse(source.SlidingCalculator);

                this.isSliding = true;
            }
            else
            {
                this.period = source.DiscountPeriodAmount;
            }

            if (this.period == 0)
            {
                this.period = target.InitialPeriod;
            }

            if (string.IsNullOrEmpty(source.MafDiscountPercent) && source.MafDiscountPercent != "0")
            {
                // 2022-11-29 sm,tg DSL WOWI goody as discount
                if (map.ContractSummaryType == EOsfContractSummaryType.GoodyAsDiscount)
                {
                    this.value = source.MafDiscount;
                }
                else
                {
                    // 2021-12 vf allways positive
                    this.value = Math.Abs(source.MafDiscount);
                }
            }
            else
            {
                this.isPercent = true;

                if (!source.MafDiscountPercent.ToString().IsNumeric())
                {
                    throw new EasyException(
                        ErrorCodes.Container.Osf.OsfPcatValue,
                        string.Format("MafDiscountPercent not nummeric:=>{0}", source.MafDiscountPercent.ToString()));
                }

                this.value = decimal.Parse(source.MafDiscountPercent);
            }
        }

        public void Apply(
            OsfPropertyMap map,
            IOsfOrder order,
            IOsfWithPrice receiver,
            Domain.PCat.Product target,
            Domain.PCat.Product source)
        {
            this.Prepare(target, source, map);

            // 2021-12-13 sm,js,ng - hürth - if period 0 then hard on 24, DSL Gigakombi discount
            if (this.period == 0)
            {
                this.period = ContractSummaryService.DefaultRuntime;
            }

            for (int i = 0; i < this.period; i++)
            {
                if (this.isPercent)
                {
                    receiver.Prices.Values[i] = receiver.Prices.Values[i] - receiver.Prices.Values[i] * Math.Abs(this.value) / 100;
                    this.model.DebugInformation.Add($"Apply percent from {source.Sku} on {target.Sku} with {this.value} % for period {i}");
                }
                else
                {
                    receiver.Prices.Values[i] = receiver.Prices.Values[i] - this.value;
                    this.model.DebugInformation.Add($"Apply value from {source.Sku} on {target.Sku} with {this.value} for period {i}");
                }
            }

            PriceInfoType priceInfo = new PriceInfoType();

            if (this.isSliding)
            {
                decimal price = this.value;

                if (this.isPercent)
                {
                    price = target.Maf;
                }

                priceInfo.AddSliding(new SlidingPriceType()
                {
                    StartingMonth = 1.ToString(),
                    EndMonth = this.period.ToString(),
                    MonthlyPriceIncTax = -price
                });
            }
            else
            {
                var sp = new SlidingPriceType()
                {
                    StartingMonth = 1.ToString(),

                    // 2022-11-29 sm,tg dsl wowi goody as discount
                    // 2022-05-12 sm -> communicate with SP & TG
                    MonthlyPriceIncTax = source.PackageSubtypeId == OSFProductInventoryCategory.Goody ? Math.Abs(this.value) : -Math.Abs(this.value) // this.value //new: -Math.Abs(this.value)
                };

                priceInfo.AddSliding(sp);
            }

            // 2022-05-11 sm in some cases we need to display 2 prices e.g. smarttech discount
            if (source.Price == 0 && source.Maf == 0 && source.PriceDiscount != 0)
            {
                priceInfo.Type = EPriceType.Both;
                priceInfo.OneTimeTotalIncTax = -Math.Abs(source.PriceDiscount);
            }

            if (map.ContractSummaryType == EOsfContractSummaryType.DiscountAsDiscount
                || map.ContractSummaryType == EOsfContractSummaryType.DiscountDynamicOptionSelected)

            // 2023-01-31 sm disabled
            // || map.ContractSummaryType == EOsfContractSummaryType.SmartTechIsBookedSkipDiscount)
            {
                order.AddDiscount(new OsfDiscount
                {
                    Name = source.Name,
                    PriceInfo = priceInfo
                });
            }
            else if (map.ContractSummaryType == EOsfContractSummaryType.DiscountDynamicOptionSelectedLeaveAsOption
                || map.ContractSummaryType == EOsfContractSummaryType.DiscountAsOption
                || map.ContractSummaryType == EOsfContractSummaryType.GoodyAsDiscount)
            {
                // readd discoutn as option
                var p = order.GetProducts().First() as IOsfProduct;

                priceInfo.Type = EPriceType.Monthly;

                if (!this.isSliding && this.period != p.Prices.Period)
                {
                    // 2022-11-29 sm,tg DSL WOWI goody as discount
                    if (map.ContractSummaryType == EOsfContractSummaryType.GoodyAsDiscount)
                    {
                        // here is self assigning so not needed ?
                        // priceInfo.SlidingPrice[0].MonthlyPriceIncTax = priceInfo.SlidingPrice[0].MonthlyPriceIncTax;
                    }
                    else
                    {
                        priceInfo.SlidingPrice[0].MonthlyPriceIncTax = -Math.Abs(priceInfo.SlidingPrice[0].MonthlyPriceIncTax);
                    }

                    priceInfo.SlidingPrice[0].EndMonth = this.period.ToString();
                    priceInfo.SkipFurtherPriceing = true;
                }

                p.AddOption(new MobileProductType()
                {
                    TechType = source.Sku,
                    Name = source.Name,
                    Feature = new string[] { StringExtensions.StripHTML(source.ServiceDescription ?? source.DisplayNameCart) },
                    PriceInfo = priceInfo,
                    Prices = new PriceArray(p.Prices.Period)
                });
            }
        }
    }

    public static class ContractSummaryExtensions
    {
        public static async Task ApplyPcat(
            this object item,
            int index,
            IOsfOrder order,
            object osf,
            IPCatService pcatService,
            int runtime = 0,
            CsOrder orderDTO = null,
            bool isService = false,
            IOsfContainer container = null,
            ContainerCache cache = null)
        {
            string osfKey = null;

            if (osf.GetType() == typeof(string))
            {
                osfKey = osf.ToString();
            }
            else
            {
                var osfObject = osf as IHasOsfKey;

                if (string.IsNullOrEmpty(osfObject.OsfKey))
                {
                    throw new EasyException(ErrorCodes.Container.Osf.OsfKeyMissing, string.Format("Item {0}", osfObject.Id));
                }
                else
                {
                    osfKey = osfObject.OsfKey;
                }
            }

            var pcat = await pcatService.GetProductAsync(osfKey);

            if (pcat == null) // for now  if not in pcat do not include
            {
                // throw new EasyException(ErrorCodes.Container.Osf.OsfLoadPCatProduct);
            }
            else
            {
                if (item is IOsfItem)
                {
                    var i = item as IOsfItem;
                    i.Name = pcat.DisplayNameCommunication;
                    i.Key = osfKey;
                }

                if (item is IOsfItemWithFeature)
                {
                    var i = item as IOsfItemWithFeature;
                    string features = pcat.GetFeatures(container.GetContainerType());
                    i.Feature = features != null ? features.Split(',').ToList().Select(x => x.Trim()).ToArray() : null;
                }

                if (item is IOsfHardware)
                {
                    var i = item as IOsfHardware;

                    i.PriceInfo = new PriceInfoType()
                    {
                        OneTimeTotalIncTax = pcat.Price
                    };

                    i.TechType = i.Key.ApplyVirtual();

                    i.Prices = new PriceArray(runtime, pcat.Maf);
                }
                else if (item is IOsfProduct && !isService)
                {
                    var i = item as IOsfProduct;

                    // 2021-11-30 sm difference stacks
                    if (container.GetContainerType() == EOsfContainerType.Mobile && (orderDTO == null ? true : !orderDTO.IsVfb))
                    {
                        i.CancellationPeriod = new RuntimeType(pcat.CancellationPeriodMobile, pcat.CancellationPeriodMobileUnit);

                        i.MinimumRuntime = new RuntimeType(pcat.InitialPeriod, pcat.CancellationPeriodMobileUnit);

                        i.AutomaticProlongation = new RuntimeType(pcat.AdditionalPeriod, pcat.CancellationPeriodMobileUnit);

                        i.Prices = new PriceArray(i.MinimumRuntime.Runtime, pcat.Maf);

                        i.PricesOriginal = new PriceArray(i.MinimumRuntime.Runtime, pcat.Maf);

                        i.SetBandwidth(new OsfBandWidth()
                        {
                            // 2023-01-31 sm we take throttle https://lightds.atlassian.net/jira/software/projects/EO/boards/31?selectedIssue=EO-2256
                            UpMax = Math.Round(pcat.BandwidthUpMax, 2),
                            DownMax = Math.Round(pcat.BandwidthDownMax, 2),
                            Unit = (BandwidthUnitType)Enum.Parse(typeof(BandwidthUnitType), pcat.BandwidthUnit.Replace("/", string.Empty)),
                            ThrottleUpMax = Math.Round(pcat.ThrottleUpMax, 2),
                            ThrottleDownMax = Math.Round(pcat.ThrottleDownMax, 2),
                            ThrottleUnit = (BandwidthUnitType)Enum.Parse(typeof(BandwidthUnitType), pcat.ThrottleUnit.Replace("/", string.Empty))
                        });
                    }
                    // 2024-11-04 sm: repeat for vfb
                    else if (container.GetContainerType() == EOsfContainerType.Mobile && (orderDTO != null && orderDTO.IsVfb))
                    {
                        // 2025-06-24 sm+sp: disabled for onenumber
                        if (string.IsNullOrEmpty(orderDTO.RvnId) && orderDTO.ActivationType != EActivationType.multiSimBooking)
                        {
                            throw new EasyException(ErrorCodes.Container.Osf.RvnIdMissing);
                        }

                        i.CancellationPeriod = new RuntimeType(pcat.CancellationPeriodMobile, pcat.CancellationPeriodMobileUnit);

                        i.AutomaticProlongation = new RuntimeType(pcat.AdditionalPeriod, pcat.CancellationPeriodMobileUnit);

                        i.MinimumRuntime = new RuntimeType(pcat.InitialPeriod == 0 ? ContractSummaryService.DefaultRuntime : pcat.InitialPeriod, pcat.CancellationPeriodMobileUnit);

                        int rt = i.MinimumRuntime.Runtime == 0 ? ContractSummaryService.DefaultRuntime : i.MinimumRuntime.Runtime;

                        var maf = pcat.Maf;

                        var rvn = cache.Rvn.Products.Where(x => x.ProductId == orderDTO.Selection.Children[0].Id && x.RvnKey == orderDTO.RvnId).FirstOrDefault();

                        var vfp = VodafoneProductHardware.Parse(osfKey);

                        if (rvn != null && rvn.Sku != null)
                        {
                            decimal discount = 0;

                            var rvnPcat = await pcatService.GetProductAsync(rvn.Sku);

                            if (rvn.MonthlyFee.HasValue)
                            {
                                maf = rvn.MonthlyFee.Value / 100;

                                if (rvn.DiscountPercent.HasValue)
                                {
                                    discount = (maf) * (decimal)rvn.DiscountPercent.Value / 100;
                                    //maf = (rvn.MonthlyFee.Value / 100) * (100 - (decimal)rvn.DiscountPercent.Value) / 100;
                                }

                                maf += vfp.GetPrice();
                            }

                            i.AddOption(new MobileProductType()
                            {
                                TechType = rvn.Sku,
                                Name = rvnPcat.Name,
                                Feature = rvnPcat.GetFeatures(container.GetContainerType()).Split('\n'),
                                PriceInfo = new PriceInfoType()
                                {
                                    SlidingPrice = new SlidingPriceType[] {
                                    new SlidingPriceType() {
                                        StartingMonth = "1",
                                        MonthlyPriceIncTax = -discount
                                    }
                                   },
                                    SkipFurtherPriceing = true
                                },
                                Prices = new PriceArray(rt, -discount)
                            });
                        }

                        i.Prices = new PriceArray(rt, maf);

                        i.PricesOriginal = new PriceArray(rt, maf);

                        if (pcat.BandwidthUpMax > 0)
                        {
                            i.SetBandwidth(new OsfBandWidth()
                            {
                                // 2023-01-31 sm we take throttle https://lightds.atlassian.net/jira/software/projects/EO/boards/31?selectedIssue=EO-2256
                                UpMax = Math.Round(pcat.BandwidthUpMax, 2),
                                DownMax = Math.Round(pcat.BandwidthDownMax, 2),
                                Unit = (BandwidthUnitType)Enum.Parse(typeof(BandwidthUnitType), pcat.BandwidthUnit.Replace("/", string.Empty)),
                                ThrottleUpMax = Math.Round(pcat.ThrottleUpMax, 2),
                                ThrottleDownMax = Math.Round(pcat.ThrottleDownMax, 2),
                                ThrottleUnit = (BandwidthUnitType)Enum.Parse(typeof(BandwidthUnitType), pcat.ThrottleUnit.Replace("/", string.Empty))
                            });
                        }
                    }
                    else if (container.GetContainerType() == EOsfContainerType.Fixed)
                    {
                        i.CancellationPeriod = new RuntimeType(pcat.CancellationPeriod);

                        i.MinimumRuntime = new RuntimeType(pcat.MinimumContractDuration, pcat.MinimumContractDurationUnit);

                        i.Prices = new PriceArray(i.MinimumRuntime.Runtime, pcat.Maf);
                        i.PricesOriginal = new PriceArray(i.MinimumRuntime.Runtime, pcat.Maf);
                    }
                    else
                    {
                        try
                        {
                            i.MinimumRuntime = new RuntimeType(pcat.MinimumContractDuration, pcat.MinimumContractDurationUnit);

                            // 2021-12-21 sm fix for cable TV 1 month
                            if (i.MinimumRuntime.Runtime == 0)
                            {
                                i.MinimumRuntime.Runtime = 1;
                                i.MinimumRuntime.PeriodType = RuntimeTypePeriodType.Month;
                            }

                            i.Prices = new PriceArray(i.MinimumRuntime.Runtime, pcat.Maf);
                            i.PricesOriginal = new PriceArray(i.MinimumRuntime.Runtime, pcat.Maf);

                            // 2022-09-16 sm fix for missing price in maf & cableTV https://lightds.atlassian.net/jira/software/projects/EO/boards/31?selectedIssue=EO-1815
                            if (pcat.Maf == 0 &&
                                pcat.DisplayPriceRepeated > 0 &&
                                pcat.PackageTypeId.Select(x => x.ToLower()).ToList().Contains(OSFBookedContractCategory.KabelTV.ToLower()))
                            {
                                i.Prices = new PriceArray(i.MinimumRuntime.Runtime, pcat.DisplayPriceRepeated);
                                i.PricesOriginal = new PriceArray(i.MinimumRuntime.Runtime, pcat.DisplayPriceRepeated);
                            }

                            i.AutomaticProlongation = new RuntimeType(int.Parse(pcat.ProlongationPeriodCable), pcat.ProlongationPeriodCableUnit);

                            i.CancellationPeriod = new RuntimeType()
                            {
                                Amount = pcat.CancellationPeriodCable,
                                PeriodType = (RuntimeTypePeriodType)Enum.Parse(typeof(RuntimeTypePeriodType), pcat.CancellationPeriodCableUnit)
                            };
                        }
                        catch
                        {
                        }

                        // for cable we add sliding prices from other source
                        ContractSummaryExtensions.AddMapOverwritePrice(pcat, i, i as IOsfWithPrice);
                    }

                    i.PriceInfo = new PriceInfoType()
                    {
                        OneTimeTotalIncTax = pcat.Price
                    };

                    // 2022-03-28 sm allways osfkey
                    i.TechType = osfKey;
                }
                else if (item is IOsfOption && isService)
                {
                    var i = item as IOsfOption;

                    if (orderDTO != null)
                    {
                        i.TechType = osfKey;

                        // i.Feature = pcat.DisplayNameInventory != null ? pcat.DisplayNameInventory.Split(',').ToList().Select(x => x.Trim()).ToArray() : null;
                        i.Feature = new string[] { pcat.GetFeatures(container.GetContainerType()) }; // != null ? pcat.SummaryText.Split(',').ToList().Select(x => x.Trim()).ToArray() : null;
                    }
                }

                if (item is IOsfWithPrice && runtime > 0)
                {
                    var i = item as IOsfWithPrice;

                    i.PriceInfo = new PriceInfoType()
                    {
                        OneTimeTotalIncTax = pcat.Price
                    };

                    i.Prices = new PriceArray(runtime, pcat.Maf);

                    // 2023-01-31 sm onenumber fix
                    if (container.GetContainerType() == EOsfContainerType.Mobile && pcat.Maf == 0 && pcat.PriceDiscount > 0)
                    {
                        i.PriceInfo.Type = EPriceType.OneTime;
                        i.PriceInfo.OneTimeTotalIncTax = -Math.Abs(pcat.PriceDiscount);
                        return;
                    }

                    // 2021-12-14 sm soho rabbat
                    if (container.GetContainerType() == EOsfContainerType.Mobile && pcat.Maf == 0 && pcat.MafDiscount > 0)
                    {
                        i.Prices = new PriceArray(runtime, -Math.Abs(pcat.MafDiscount));
                    }

                    // 2021-02-14 sm dsl regio
                    if (container.GetContainerType() == EOsfContainerType.Fixed && pcat.Maf > 0)
                    {
                        i.PriceInfo.OneTimeTotalIncTax = null;
                        i.PriceInfo.Type = EPriceType.Monthly;
                        i.Prices = new PriceArray(runtime, pcat.Maf);
                    }

                    // 2023-01-04 sm EO-3545 - prefer slidingprices before maf 
                    if (container.GetContainerType() == EOsfContainerType.Cable && i is IOsfHardware)
                    {
                        bool takeSliding = false;

                        // 2023-01-04 sm EO-3545 - only if configured in propmaps.
                        if (cache.Maps != null
                            && cache.Maps.Where(x => x.ContractSummaryType == EOsfContractSummaryType.PreferSlidingPrice && x.TargetId == i.TechType).Count() > 0
                            && !string.IsNullOrEmpty(pcat.PriceSliding))
                        {
                            if (pcat.PriceSliding != null)
                            {
                                takeSliding = true;
                            }
                        }

                        // 2024-05-28 sm - prefer sliding prices if both present.
                        else if (pcat.Maf > 0 && !string.IsNullOrEmpty(pcat.PriceSliding))
                        {
                            takeSliding = true;
                        }

                        if (takeSliding)
                        {
                            // reset current prices - it wilbe recreated below
                            i.Prices = null;
                            ContractSummaryExtensions.AddMapOverwritePrice(pcat, i as IOsfWithRuntime, i as IOsfWithPrice);
                        }
                    }
                }

                if (item is IOsfOption &&
                    isService &&
                    (container.GetContainerType() == EOsfContainerType.Mobile || container.GetContainerType() == EOsfContainerType.Cable))
                {
                    var ip = item as IOsfWithPrice;

                    if (ip.PriceInfo != null)
                    {
                        if (pcat.Price == 0)
                        {
                            ip.PriceInfo.Type = EPriceType.Monthly;
                            ip.PriceInfo.OneTimeTotalIncTax = null;
                        }
                        else
                        {
                            ip.PriceInfo.SlidingPrice = null;
                            ip.PriceInfo.Type = EPriceType.OneTime;
                        }

                        // 2022-09-21 sm pricetype from osfpropertymap
                        if (osf != null && osf is OptionDTO)
                        {
                            var o = osf as OptionDTO;

                            if (o.PriceType == EPriceType.OneTime)
                            {
                                ip.PriceInfo.Type = EPriceType.OneTime;
                            }
                        }
                    }

                    // 2021-12-06 sm add option with sliding price depending on the sliding_calculator
                    if (pcat.IsOptionDiscountSliding)
                    {
                        if (container.GetContainerType() == EOsfContainerType.Cable)
                        {
                            var p = order.GetProducts().ElementAt(index);
                            ContractSummaryExtensions.AddMapOverwritePrice(pcat, p as IOsfProduct, ip as IOsfWithPrice);
                        }
                        else
                        {
                            new PriceMapper().Apply(pcat, item);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Will overwrite the prices for cable depending on specified fields in pcat.
        /// </summary>
        /// <param name="pcat">Info from PCAT.</param>
        /// <param name="runtimeItem">Item with runtime.</param>
        /// <param name="target">Target object to get the prices.</param>
        private static void AddMapOverwritePrice(Domain.PCat.Product pcat, IOsfWithRuntime runtimeItem, IOsfWithPrice target)
        {
            try
            {
                int[] months = new int[0];

                decimal[] prices = new decimal[0];

                int runtime = GetRuntime(pcat, runtimeItem);

                if (pcat.PriceSliding == null)
                {
                    months = new int[1] { runtime };

                    prices = new decimal[1] { ParsePCatNumber(pcat.PriceRepeated) };
                }
                else
                {
                    months = pcat.PriceSliding.Split(':').Select(x => string.IsNullOrEmpty(x) ? 0 : int.Parse(x)).ToArray();

                    prices = pcat.PriceRepeated.Split(':').Select(x => string.IsNullOrEmpty(x) ? 0 : ParsePCatNumber(x)).ToArray();
                }

                PriceArray arr = new PriceArray(runtime);

                if (target.Prices == null)
                {
                    target.Prices = arr;
                }

                Func<int, int> getIndex = (check) =>
                {
                    for (int i = 0; i < months.Length; i++)
                    {
                        if (check < months[i] || months[i] == 0)
                        {
                            return i;
                        }
                    }

                    return 0;
                };

                for (int i = 0; i < arr.Period; i++)
                {
                    int j = getIndex(i);

                    target.Prices.Values[i] = prices[j];
                }
            }
            catch
            {
                // todo: (sm 2021-01-01) add log
            }
        }

        private static int GetRuntime(Domain.PCat.Product pcat, IOsfWithRuntime runtimeItem)
        {
            // default case - item has its own runtime.
            if (runtimeItem != null && runtimeItem.MinimumRuntime != null && runtimeItem.MinimumRuntime.IsNumeric())
            {
                return int.Parse(runtimeItem.MinimumRuntime.Amount);
            }
            else
            {
                return ContractSummaryService.DefaultRuntime;
            }
        }

        public static EOsfContainerType GetContainerType(this IOsfContainer container)
        {
            if (container is csFixedNet)
            {
                return EOsfContainerType.Fixed;
            }
            else if (container is csMobilePostPaid)
            {
                return EOsfContainerType.Mobile;
            }
            else
            {
                return EOsfContainerType.Cable;
            }
        }

        public static decimal ParsePCatNumber(string value)
        {
            NumberStyles styles = NumberStyles.Any;
            CultureInfo provider = new CultureInfo("de-DE");

            return decimal.Parse(value, styles, provider);
        }
    }

    public class PriceMapper
    {
        public void Apply(
            Domain.PCat.Product pcat,
            object item)
        {
            if (item is IOsfOption)
            {
                this.ApplyOption(item as IOsfOption, pcat);
            }
        }

        private void InitOnetime(IOsfWithPrice item)
        {
            if (item.PriceInfo == null)
            {
                item.PriceInfo = new PriceInfoType()
                {
                    Type = EPriceType.OneTime
                };
            }
        }

        private void InitMonthly(IOsfWithPrice item, int period)
        {
            if (item.PriceInfo == null)
            {
                item.PriceInfo = new PriceInfoType()
                {
                    Type = EPriceType.Monthly,
                };
            }

            if (item.Prices == null)
            {
                item.Prices = new PriceArray(period);
            }
        }

        private void ApplyOption(IOsfOption option, Domain.PCat.Product pcat)
        {
            if (pcat.IsOptionDiscountSliding)
            {
                this.InitMonthly(option as IOsfWithPrice, pcat.SlidingCalculatorNumber);
                this.ApplyOptionDiscountMonthly(option, pcat);
            }
        }

        private void ApplyOptionDiscountMonthly(IOsfWithPrice option, Domain.PCat.Product pcat)
        {
            for (int i = 0; i < pcat.SlidingCalculatorNumber; i++)
            {
                option.Prices.Values[i] = -Math.Abs(pcat.MafDiscount);
            }
        }
    }

    public enum EContractSummaryCustomerType
    {
        NULL,

        /// <summary>
        /// Festnetz-Kundennummer/DSL
        /// </summary>
        CCB,

        /// <summary>
        /// KIAS-Kundennummer/VF Mobile
        /// </summary>
        BAN,

        /// <summary>
        /// Vodafone Kabel Deutschland Kunden
        /// </summary>
        VKD,

        /// <summary>
        /// Mehrere Kundennummern folgen in MultiKundennummern
        /// </summary>
        MULTI,

        /// <summary>
        /// UnityMedia-Kunden Baden-Württemberg
        /// </summary>
        UnityBW,

        /// <summary>
        /// UnityMedia-Kunden Hessen
        /// </summary>
        UnityHE,

        /// <summary>
        /// UnityMedia-Kunden Nordrhein-Westfalen
        /// </summary>
        UnityNW
    }

    public enum EKundenklasse
    {
        /// <summary>
        /// UnityMedia für Privatkunden
        /// </summary>
        UMC,

        /// <summary>
        /// UnityMedia für Geschäftskunden
        /// </summary>
        UMB,

        /// <summary>
        /// VKD-Kundensegment für Privatkunden
        /// </summary>
        KDR,

        /// <summary>
        /// VKD-Kundensegment für Geschäftskunden
        /// </summary>
        KDB,

        /// <summary>
        /// KIAS-Kundensegment für Privatkunden (mit 1260_InfoMail_CCC eingeführt).
        /// </summary>
        MFR,

        /// <summary>
        /// Vodafone-Privatkunden (Massenmarkt)
        /// </summary>
        VE,

        /// <summary>
        /// pivate customer (RDF_Kundenklasse Values mail)
        /// </summary>
        OSFC,

        /// <summary>
        /// soho customers (RDF_Kundenklasse Values mail)
        /// </summary>
        OSFS,

        /// <summary>
        /// Business customers (RDF_Kundenklasse Values mail)
        /// </summary>
        OSFB
    }

    public class CableBusinessUnitId
    {
        public const string VKD = "VKD";

        /// <summary>
        /// UnityHE
        /// </summary>
        public const string UMEHSN = "UME-HSN";

        /// <summary>
        /// UnityBW
        /// </summary>
        public const string UMEKBW = "UME-KBW";

        /// <summary>
        ///  UnityNW
        /// </summary>
        public const string UMENRW = "UME-NRW";
        public const string UNKNOWN = "UNKNOWN";
    }
}
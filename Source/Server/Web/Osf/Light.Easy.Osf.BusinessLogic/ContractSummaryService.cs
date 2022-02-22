namespace Light.Easy.Osf.BusinessLogic
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.BusinessLogic.Models;
    using Light.Easy.Osf.Domain.BundleModels;
    using Light.Easy.Osf.Domain.Common;
    using Light.Easy.Osf.Domain.CustomerSearchModels;
    using Light.Easy.Osf.Domain.DocumentModels;
    using Light.Easy.Osf.Domain.InstalledBaseModels;
    using Light.Easy.Osf.Domain.Settings;
    using LigReference;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Reflection;
    using System.Text;
    using System.Threading.Tasks;
    using System.Xml;
    using System.Xml.Serialization;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Common.Utils;
    using static Light.Easy.Domain.Common.Constants;
    using System.Globalization;
    using MassTransit;
    using Light.Easy.Web.EPM.Domain.Messages;
    using Light.Easy.Osf.BusinessLogic;
    using Light.Easy.Osf.Domain.ContractSummaryModels;
    using Light.Easy.ContractSummary.Domain;

    internal class ContractSummaryService : IContractSummaryService
    {
        const string easyPortal = "EASYPORTAL";

        private readonly ICache cache;
        private readonly IPCatService pcatService;
        private readonly ILigService ligService;

        private readonly IHttpHelperService httpHelperService;

        private ContainerCache containerCache;

        private IEnumerable<KeyValuePair<Guid, ProductDTO>> basket;

        private OperationContext context;
        private ContractSummaryModel result = new ContractSummaryModel();
        private readonly ILogger logger;
        private readonly OsfSettings settings;
        private readonly IBus bus;
        private readonly IOsfBasketService basketService;

        public ContractSummaryService(IPCatService pcatService,
            ICache cache,
            ILigService ligService,
            ILogger<ContractSummaryService> logger, 
            IHttpHelperService httpHelperService,
            IOptionsMonitor<OsfSettings> settings,
            IBus bus,
            IOsfBasketService basketService)
        {
            this.pcatService = pcatService ?? throw new ArgumentNullException(nameof(pcatService));
            this.cache = cache;
            this.basketService = basketService;
            this.ligService = ligService;
            this.logger = logger;
            this.httpHelperService = httpHelperService;
            this.containerCache = new ContainerCache(this.cache);
            this.settings = settings.CurrentValue ?? throw new ArgumentNullException(nameof(settings));
            this.bus = bus;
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

        /*
        public async Task<object> Prepare1(OperationContext context)
        {
            this.context = context;

            var process = context.Model as ProcessDTO;

            // 2021-12-22 sm split cable orders in separate items so tehy appear on separate CS
            this.SplitCable(ref process);

            List<IEnumerable<ProductDTO>> multiBasketForCrosseling = new List<IEnumerable<ProductDTO>>();

            this.result.cs = new cs()
            {
                ContractSummaryId = process.Id.ToString()
            };

            if (process.eEasy3LogicalBusinessCasesForCS == EEasy3LogicalBusinessCasesForCS.contractExtensionWithCurrentTariff)
            {
                var productInventory = await this.LoadCustomerFromCustomerSearchAndInstallBase(process.Customer, this.context.Id);
                // 2022-01-29 sm disabled becaust it empties the selection object
                // process = MapInfoForTheBookedContract(productInventory, process);
            }
            else if (process.eEasy3LogicalBusinessCasesForCS == EEasy3LogicalBusinessCasesForCS.contractExtensionWithNewTariff)
            {
                // call isntallbase again but mark only the services and add the new ones obviously the product sub will not be there 
                // mark services only from installbase if the user deselected one of them - remove it 
                // add the services the user have decided to add on his own too by the ui
                //  in this case the booked  services will not be there , but new ones selected from user will be 
                var productInventory = await this.LoadCustomerFromCustomerSearchAndInstallBase(process.Customer, this.context.Id);

                if (productInventory.products != null && productInventory.products.Count > 0)
                {
                    var services = productInventory.products.Where(x => (x.category == OSFProductInventoryCategory.Option || x.category == OSFProductInventoryCategory.Discount)
                     && x.productOffering != null && x.productOffering.contractSummaryVisibility).ToList();

                    //dont map product or hardware(DSL only)
                    // in this case the booked products osfkeys will come from installbase, the ones the user has selected manually osfkeys will come from EPM
                    // product  osfkeys comes from EPM

                    Tree selection = process.Orders[0].Selection; //always will be one in this BC              

                    if (process.Orders[0].ServicesRemoveList.Count > 0 && process.Orders[0].ServicesRemoveList[0] == "")
                    {
                        process.Orders[0].ServicesRemoveList = new List<string>();
                    }

                    services.ForEach(ser =>
                    {
                        Tree treeElement = new Tree(ser.id);
                        treeElement.OsfKey = ser.productOffering.id;
                        treeElement.Category = ser.category;

                        if (process.Orders[0].ServicesRemoveList.Count > 0)
                        {
                            if (!process.Orders[0].ServicesRemoveList.Any(s => ser.id.Contains(s))) // if true dont add, the user wants one of his booked services removed
                            {
                                selection.Children[0].Children.Add(treeElement);
                            }
                        }
                        else
                        {
                            selection.Children[0].Children.Add(treeElement);
                        }
                    });

                    process.Orders[0].Selection = selection;
                }
            }
            else if (process.eEasy3LogicalBusinessCasesForCS == EEasy3LogicalBusinessCasesForCS.vodafoneBookService)
            {
                // PRocessdto with one orderdto
                // inside we will have product sub booked services PLUS services the user added
                // call customersearch installbase NO GIGAKOMBI

                var productInventory = await this.LoadCustomerFromCustomerSearchAndInstallBase(process.Customer, this.context.Id, process.Orders[0].BrandId);
                process = MapInfoForTheBookedContract(productInventory, process);

               // process = MapInfoForTheBookedContract(productInventory, process);
            }
            else if (process.eEasy3LogicalBusinessCasesForCS == EEasy3LogicalBusinessCasesForCS.crosseling)
            {
                var productInventory = await this.LoadCustomerFromCustomerSearchAndInstallBase(process.Customer, this.context.Id); // responsible only for the bookedContract

                process = MapInfoForTheBookedContract(productInventory, process);

                for (int i = 0; i < process.Orders.Count; i++)
                {
                    var el = process.Orders[i];
                    el.Selection.BrandKey = el.BrandId;
                    el.Selection.ActivationType = el.ActivationType;
                    var client = this.bus.CreateRequestClient<ILoadBasketRequest>();
                    using (var request = client.Create(new
                    {
                        CorrelationId = this.context.Id,
                        context = el
                    }))
                    {
                        var response = await request.GetResponse<ILoadBasketResponse>();
                        List<ProductDTO> basketFromEPM = response.Message.products.ToList<ProductDTO>();
                        basketFromEPM[0].ActivationType = el.ActivationType; //even if 2 products activationtype is the same 
                        basketFromEPM[0].BrandKey = el.BrandId; //even if 2 products brand is the same 
                        basketFromEPM[0].Index = i;

                        multiBasketForCrosseling.Add(basketFromEPM);
                    }
                }

                // hide for now eventually use the GK endpoint
                //var responseGK = await this.LoadGigakombiEligibility(process.Customer, multiBasketForCrosseling);
            }

            var indexOrder = -1;

            foreach (var order in process.Orders)
            {
                indexOrder++;

                var container = this.InitializeContainer(order);

                // v.g. this step will now happen here (used to be within Process) in crosseling when we can do a GK in order to do the GK req we need the mapped osfkeys from
                // both epm and installbase
                if (process.eEasy3LogicalBusinessCasesForCS == EEasy3LogicalBusinessCasesForCS.crosseling)
                {
                    var foundBasket = multiBasketForCrosseling.FirstOrDefault(x => x.ToList()[0].Index == indexOrder);
                    this.basket = foundBasket;
                }
                else
                {
                    order.Selection.BrandKey = order.BrandId;

                    order.Selection.ActivationType = order.ActivationType;

                    var client = this.bus.CreateRequestClient<ILoadBasketRequest>();

                    using (var request = client.Create(new
                    {
                        CorrelationId = this.context.Id,
                        context = order
                    }))
                    {
                        var response = await request.GetResponse<ILoadBasketResponse>();

                        this.basket = response.Message.products.ToList<ProductDTO>();
                    }
                }

                await this.Process(container, order, process.eEasy3LogicalBusinessCasesForCS);

                this.result.cs.AddContainer(container);
            }

            if (process.Orders.Count == 1) //v.g. 19.07.2021 monitor this section, probably not needed since we map this section in the xml individually by containertype, for multicase is not usable
            {
                //this.ConfigureCommunication(this.result, process);
            }

            var test = JsonConvert.SerializeObject(this.result.cs);

            return this.result;
        }
        */

        public async Task<object> Prepare(OperationContext context)
        {
            this.context = context;

            var process = context.Model as CsProcess;

            // 2021-12-22 sm split cable orders in separate items so tehy appear on separate CS
            this.SplitCable(ref process);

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
                    continue;

                var container = this.InitializeContainer(order);

                await this.Process(container, order);

                this.result.cs.AddContainer(container);
            }

            if (process.Orders.Count == 1) //v.g. 19.07.2021 monitor this section, probably not needed since we map this section in the xml individually by containertype, for multicase is not usable
            {
                //this.ConfigureCommunication(this.result, process);
            }

            var test = JsonConvert.SerializeObject(this.result.cs);

            return this.result;
        }

        //void ConfigureCommunication(ContractSummaryModel data, ProcessDTO process)
        //{
        //    // in the first version we support only single order
        //    var order = process.Orders.First();
        //    var product = this.basket.Where(x => x.Id == order.Selection.Children[0].Id).First();

        //    data.communicationConfiguration = new KommunikationsKonfiguration()
        //    {
        //        kommunikationsZeitpunkt = DateTime.Now,
        //        dokumentenFormat = DokumentenFormat.letter,
        //        Item = KommunikationsArt.esb,
        //        //mandant = Mandant.KD,
        //        //useCase = "CableCS",
        //        archiv = false, //ToDo: <!-->var: Bei der erstellen der CS auf "false" setzen, wenn der Auftrag erfolgreich durchgegangen ist auf "true" <!-->  
        //        kommunikationDurchfuehren = true,
        //        quellenId = ContractSummaryService.easyPortal,
        //        auftraggeber = ContractSummaryService.easyPortal,
        //        externeId = order.Id.ToString(),
        //        kostenTraeger = ContractSummaryService.easyPortal,
        //        suppressionBestaetigeVersandEvent = false
        //    };

        //    if (order.BrandId == BrandKeys.Vodafone && product.CreditDebitType == Easy.Domain.Common.Enums.ECreditDebitType.postpaid)
        //    {
        //        data.communicationConfiguration.mandant = Mandant.MMC;
        //    }
        //    else if (order.BrandId == BrandKeys.Vodafone && product.CreditDebitType == Easy.Domain.Common.Enums.ECreditDebitType.prepaid)
        //    {
        //        data.communicationConfiguration.mandant = Mandant.MMO;
        //    }
        //    else if (order.BrandId == BrandKeys.Dsl)
        //    {
        //        data.communicationConfiguration.mandant = Mandant.A;
        //    }
        //    else
        //    {
        //        data.communicationConfiguration.mandant = Mandant.KD;
        //    }

        //    data.communicationOrder = new KommunikationsAuftrag()
        //    {
        //        version = "01.00",
        //        applikationsId = ContractSummaryService.easyPortal,
        //        MasterData = new MasterData()
        //        {
        //            Identification = new IdentificationType() { DocumentType = "3100_Gen_ContractSummary" },
        //            DispatchInfo = new DispatchInfoType()
        //            {
        //                Receiver = new DispatchInfoTypeReceiver()
        //                {
        //                    Kundennummer = "000000000", //for BNT allways Zeros
        //                    //KundennummerArt = "VKD",
        //                    //Kundenklasse = "KDR",
        //                    Sprache = DispatchInfoTypeReceiverSprache.ger,
        //                    ItemsElementName = new LigReference.ItemsChoiceType[] { LigReference.ItemsChoiceType.Anrede, LigReference.ItemsChoiceType.Nachname },
        //                    Items = new string[] { string.Empty, order.Customer == null ? process.Customer.Surname : order.Customer.Surname },
        //                    Ort = order.Customer == null ? process.Customer.Address.City : order.Customer.Address.City,
        //                },
        //                Briefdatum = DateTime.Now.Date,
        //            },
        //        },
        //        Inhalt = new Inhalt() { mitRueckantwort = false },
        //    };

        //    this.ApplyCustomerType(data.communicationOrder, order);
        //}

        CsProcess FilterOrders(CsProcess process)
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

        void SplitCable(ref CsProcess process)
        {
            for (int i = 0; i < process.Orders.Count; i++)
            {
                var o = process.Orders[i];

                if (o.BrandId == BrandKeys.Cable)
                {
                    if (o.Selection.Children.Count > 1)
                    {
                        for (int j = 1; j < o.Selection.Children.Count; j++)
                        {
                            process.Orders.Add(new CsOrder()
                            {
                                Id = Guid.NewGuid(),
                                BrandId = o.BrandId,
                                Selection = new CsTree()
                                {
                                    Children = new List<CsTree>() {
                                        o.Selection.Children[j]
                                    }
                                }
                            });
                        }

                        o.Selection.Children = o.Selection.Children.Take(1).ToList();
                    }
                }
            }
        }

        void ApplyCustomerType(KommunikationsAuftrag data, OrderDTO order)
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

            data.MasterData.DispatchInfo.Receiver.Kundenklasse = "KDR"; //KAD ist kein CommonLayout zugeordnet. v.g.
        }

        async Task<ProductInventory> LoadCustomerFromCustomerSearchAndInstallBase(CustomerDTO customer, Guid mainOperationId,string brandKey = null)
        {
            try
            {
                //Random rnd = new Random();
                ProductInventory inventory = new ProductInventory();
                CustomerRequestModel modelCS = new CustomerRequestModel()
                {
                    phoneNumber = customer.Contracts[0].Msisdn, //API is ok even if the number might be witha  separated area code e.g. 0171  12345
                    givenName = customer.Firstname,
                    familyName = customer.Surname,
                    city = customer.Address.City,
                    postalCode = customer.Address.Zip,
                    birthDate = customer.Birthday?.ToString("yyyy-MM-dd"),
                    parentOperationId = mainOperationId
                };

                InstalledBaseRequestModel modelIB = new InstalledBaseRequestModel()
                {
                    parentOperationId = mainOperationId,
                    phoneNumber = MsisdnHelper.ToGermanMsisdn(customer.Contracts[0].Msisdn)
                };

                var processedEndPoint = 0;
                string osfCustomerId = "";

                var endPoint = "/search";
                var resp = await this.httpHelperService.MakeRequest<CustomerResponseModel>(modelCS, settings.CustomerSearch, endPoint);
                if (resp.Ok)
                {
                    CustomerResponseModel respModel = JsonConvert.DeserializeObject<CustomerResponseModel>(resp.Data.ToString());

                    //the possibilities are the customer might have a VF contract and  a kabel contract , find the vf one, also isnide the account[] we might have double info about 2 vf contracts
                    // the good things is customerid is always the same in this two vf contracts
                    Domain.CustomerSearchModels.Customer customerFromCustomerSearch = new Domain.CustomerSearchModels.Customer();

                    if(brandKey!=null && brandKey == BrandKeys.Dsl)
                    {
                        customerFromCustomerSearch = respModel.customers.FirstOrDefault(x => x.account.ToList()[0].name == "Fixed");

                        if (string.IsNullOrEmpty(customer.CustomerId))
                        {
                            customer.CustomerId = customerFromCustomerSearch.id.ToNummericString();
                        }
                    }
                    else
                    {
                        customerFromCustomerSearch = respModel.customers.FirstOrDefault(x => x.account.ToList()[0].name == "Mobile");
                    }

                    if (customerFromCustomerSearch != null && customerFromCustomerSearch.contactMedium != null)
                    {
                        var addressFromCustomerSearch = customerFromCustomerSearch.contactMedium.FirstOrDefault(x => x.mediumType == "Address");

                        if (addressFromCustomerSearch != null)
                        {
                            customer.Address.Id = addressFromCustomerSearch.characteristic.ToList().Select(x => x.id).First();
                            osfCustomerId = customerFromCustomerSearch.id;
                            processedEndPoint = 1;
                        }
                    }
                }

                if (processedEndPoint == 1)
                {
                    endPoint = "/installedbase";
                    modelIB.osfCustomerId = osfCustomerId;
                    var respIB = await this.httpHelperService.MakeRequest<Stream>(modelIB, settings.InstalledBase, endPoint);
                    if (respIB.Ok)
                    {
                        StreamReader reader = new StreamReader(respIB.Data as Stream);
                        string json = reader.ReadToEnd();

                        if (!string.IsNullOrEmpty(json))
                        {
                            var respModel = JsonConvert.DeserializeObject<InstalledBaseResponseModel>(json);

                            var productInventory = new ProductInventory();

                            if(brandKey != null && brandKey == BrandKeys.Dsl)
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

                if (brandKey == null) //for dsl we need it
                {
                    // 2021-12-14 sm, js - remove products etc because of SpeedUp 1 GB in vf vvl
                    inventory.products = inventory.products.Where(x => x.ProductCategory == EProductCategory.Tariff).ToList();
                }

                return inventory;
            }
            catch (Exception e)
            {
                this.logger.LogError($"Cannot load customer from installbase: {e}");
                throw new EasyException(ErrorCodes.Container.Osf.OsfInstallbaseCustomerSearchProblem, e);
            }
        }

        async Task<List<IEnumerable<ProductDTO>>> LoadGigakombiEligibility(CustomerDTO customer, List<IEnumerable<ProductDTO>> contracts, Guid mainOperationId)
        {
            try
            {
                Random rnd = new Random();
                var endPoint = "/bundle/eligibility";
                var headerModel = new BundleRequestModel
                {
                    parentOperationId = mainOperationId,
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
                        cartItems.Add(product.OsfKey); //according to the docu they want the product here too.....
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
                            //locality = "Munchen", //???????? lets move it for now //its not working with this
                            //addressId = customer.Address.Id // lets move it for now //its not working with this
                        };
                        container.cartItemSkus = new List<string>();
                        var cartItems = new List<string>();
                        cartItems.Add(product.OsfKey);
                        cartItems.Add(product.Hardware[0].OsfKey); //for now only 1 hardware  for dsl
                        cartItems.AddRange(product.Options.Select(x => x.OsfKey));
                        container.phoneNumber = customer.Contracts[0].Msisdn;
                        container.serviceLineId = customer.ProductInventoryIdFromInstallBase;

                        container.cartItemSkus = cartItems;

                        containers.Add(container);
                    }
                    else if (x.ToList()[0].BrandId == BrandKeys.Cable && x.ToList()[0].ActivationType == EActivationType.actDefault)
                    { //for now in this case where we do crosseling  kabel multibasekt case will not be possible cuz we will limit the GK UI
                      // maybe in the future kabel multibcase should have the kip product as a third separated element

                    }
                    else if (x.ToList()[0].BrandId == BrandKeys.Vodafone && x.ToList()[0].ActivationType == EActivationType.actDefault)
                    {

                    }
                });

                bodyModel.offerContainer = containers;
                //var test  = JsonConvert.SerializeObject(bodyModel, new JsonSerializerSettings { Formatting = Newtonsoft.Json.Formatting.Indented });
                //bodyModel = JsonConvert.DeserializeObject<BundleEligibilityRequestModel>(, new JsonSerializerSettings { Formatting = Newtonsoft.Json.Formatting.Indented });
                var respBE = await this.httpHelperService.MakeRequest<Stream>(headerModel, settings.InstalledBase, endPoint, bodyModel);
                if (respBE.Ok)
                {
                    StreamReader reader = new StreamReader(respBE.Data as Stream);
                    string json = reader.ReadToEnd();
                    var respModel = JsonConvert.DeserializeObject<BundleEligibilityResponseModel>(json);
                    var isBundleEligible = respModel.isBundleEligible;
                    if (isBundleEligible)
                    {
                        var oCtariffsIds = respModel.offerContainer.Select(x => x.tariff);//from Bundel tarrifs ids
                        foreach (var t in oCtariffsIds)
                        {
                            var cotract = contracts.Where(x => x.Any(y => y.OsfKey == t));//from our contracts osfKeys
                            if (cotract.Count() > 0)
                            {
                                var productOffer = respModel.offerContainer.Where(x => x.tariff == t);//take tariff object
                                var productOffering = productOffer.ToList()
                                    .Select(x =>
                                        x.productOffering
                                            .Where(p => p.action == "ADD" && p.contractSummaryVisibility));

                                if (productOffering.Count() > 0)
                                {
                                    //bundle adds options or hardwares to posible tariffs. Bundle dont add tariffs.
                                    var curentCotract = cotract.ToList().FirstOrDefault().FirstOrDefault();
                                    var options = productOffering.ToList().First()
                                        .Where(x => x.category == OSFProductInventoryCategory.Option)
                                        .Select(x => new OptionDTO
                                        {
                                            OsfKey = x.id,
                                        }).ToList();

                                    if (options.Count() > 0)
                                    {
                                        curentCotract.Options.AddRange(options);
                                    }

                                    var hardware = productOffering.ToList().First()
                                       .Where(x => x.category == OSFProductInventoryCategory.Hardware)
                                       .Select(x => new HardwareDTO
                                       {
                                           //ActivationType = ???
                                           //BrandId = y.packageTypeId,???
                                           OsfKey = x.id,
                                       }).ToList();

                                    if (hardware.Count() > 0)
                                    {
                                        curentCotract.Hardware.AddRange(hardware);
                                    }
                                }
                            }
                        };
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

        IOsfContainer InitializeContainer(CsOrder order)
        {
            switch (order.BrandId)
            {
                case BrandKeys.Dsl:
                    return (new csFixedNet()).Create(null);
                case BrandKeys.Vodafone:
                    return (new csMobilePostPaid()).Create(null);
                case BrandKeys.Cable:
                    return (new CableContractType()).Create((c)=> {
                        ((CableContractType)c).LegalPartnerId = LigService.GetCableLegalPartner(order);
                    });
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

        object InitializeBandwidth(IOsfContainer container) =>
           container.GetContainerType() switch
           {
               // EOsfContainerType.Cable => new MobileContractTypeHardware(),
               // EOsfContainerType.Fixed => new MobileContractTypeHardware(),
               EOsfContainerType.Mobile => new MobileProductTypeBandwidth(),
               _ => throw new EasyException(ErrorCodes.Internal.UnknownError)
           };

        IOsfOption InitializeOption(IOsfContainer container) =>
            container.GetContainerType() switch
            {
                EOsfContainerType.Cable => new CableProductType(),
                EOsfContainerType.Mobile => new MobileProductType(),
                EOsfContainerType.Fixed => new FixedNetProductType(),
                _ => throw new EasyException(ErrorCodes.Internal.UnknownError)
            };

        async Task Process(IOsfContainer container, CsOrder order)
        {
            var indexProduct = -1;

            var csOrder = container.GetOrder();

            var product = this.basket.Where(x => x.Key == order.Id).First().Value;

            indexProduct++;

            var csProduct = this.InitializeProduct(container);

            var productKey = container.GetContainerType() != EOsfContainerType.Mobile ? product.OsfKey : product.OsfKey + product.Hardware[0].OsfKey;

            if (container.GetContainerType() == EOsfContainerType.Mobile)
            {
                if (container.GetContainerType() == EOsfContainerType.Mobile && order.ActivationType == Easy.Domain.Common.Enums.EActivationType.bookService)
                {
                    await csProduct.ApplyPcat(indexProduct, csOrder, productKey, this.pcatService, 0, order, false, container);
                }
                else
                {
                    await csProduct.ApplyPcat(indexProduct, csOrder,
                        productKey,
                        this.pcatService, 0, order, false, container);
                }
            }
            else
            {
                await csProduct.ApplyPcat(indexProduct, csOrder, product, this.pcatService, 0, order, false, container);
            }

            var csHardware = this.InitializeHardware(container);

            if (container.GetContainerType() == EOsfContainerType.Mobile
                && order.ActivationType == EActivationType.vvlMitVfHardware)
            {
                if (order.Articles == null || order.Articles.Count == 0)
                {
                    throw new EasyException(ErrorCodes.Container.Osf.OsfArticleMissing);
                }

                var article = order.Articles.First();

                await csHardware.ApplyPcat(indexProduct, csOrder, "S00" + article.Id, this.pcatService, csProduct.MinimumRuntime.Runtime, null, false, null);

                csHardware.PriceInfo.Type = EPriceType.OneTime;
                csHardware.PriceInfo.OneTimeTotalIncTax = (decimal.Parse(article.NetoPrice) * (decimal)1.19) / 100;
            }
            else if (container.GetContainerType() != EOsfContainerType.Mobile)
            {
                await csHardware.ApplyPcat(indexProduct, csOrder, product.Hardware[0], this.pcatService, csProduct.MinimumRuntime.Runtime, null, false, null);
            }
            else
            {
                csHardware = null;
            }

            this.ApplySelection(container.GetContainerType(), product, product.Options);

            csOrder.AddProduct(csProduct);

            if (product.Options != null)
            {
                foreach (var option in product.Options)
                {
                    var csOption = this.InitializeOption(container);

                    await csOption.ApplyPcat(indexProduct, csOrder, option, this.pcatService, csProduct.MinimumRuntime.Runtime, order, true, container);

                    if (csOption.Key != null)
                    {
                        if (this.ApplyMap(csOrder, product.OsfKey, option.OsfKey, csOption))
                        {
                            csProduct.AddOption(csOption);
                        }
                    }
                }
            }

            if(csHardware != null)
                csOrder.AddHardware(csHardware);

            await this.ApplyMaps(product, order, container, csOrder, csProduct);

            this.Calculate(csOrder);

            this.ApplyOrderTotals(csOrder);

            XmlSerializer xmlserializer = new XmlSerializer(container.GetType()); //keep for testing

            StringBuilder sb = new StringBuilder();
            using XmlWriter writer = XmlWriter.Create(sb);
            xmlserializer.Serialize(writer, container);
            writer.Close();

            string test = sb.ToString();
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
        async Task ApplyMaps(ProductDTO product,
            CsOrder order,
            IOsfContainer container,
            IOsfOrder csOrder,
            IOsfProduct csProduct)
        {
            var mapsAll = this.FilterMaps(product, order.BrandId);

            var mapsL1 = this.containerCache.Maps.Where(x => x.ContractSummaryType != EOsfContractSummaryType.ApplyPeriodShiftFromSource).ToList();

            foreach (var m in mapsL1)
            {
                try
                {
                    System.Diagnostics.Trace.WriteLine(m.SourceId + "=>" + m.TargetId);
                    if (m.ContractSummaryType == EOsfContractSummaryType.SetPrice)
                    {
                        this.ApplyPrice(csOrder, csProduct.Key, m);
                    }
                    else if (m.ContractSummaryType == EOsfContractSummaryType.AddOptionToBasketIfTargetInBasket)
                    {
                        await this.AddOptionToTarget(container, csOrder, csProduct, m);
                    }
                    else if (m.ContractSummaryType == EOsfContractSummaryType.Bandwidth) // this does not apply to VF mobile  where this element is part of the product call
                    {
                        this.ApplyBandwidth(container, csOrder, csProduct.Key, m);
                    }
                    else if (m.ContractSummaryType == EOsfContractSummaryType.Fee)
                    {
                        // 2021-12-04 sm only for BNT
                        // 2021-12-09 sm added for partnerCard
                        if (    order.ActivationType == EActivationType.actDefault
                            || order.ActivationType == EActivationType.portDefault
                            || order.ActivationType == EActivationType.partnerCard
                            || order.ActivationType == EActivationType.partnerCardPortation)
                            this.ApplyFee(csOrder, csProduct.Key, m);
                        //if (csEXistingCustomerLogicalType == EEasy3LogicalBusinessCasesForCS.newActivationRelatedCases || csEXistingCustomerLogicalType == EEasy3LogicalBusinessCasesForCS.partnerCardRelatedCases)

                    }
                    else if (m.ContractSummaryType == EOsfContractSummaryType.Discount)
                    {
                        this.ApplyDiscount(container, csOrder, csProduct.Key, m, this.containerCache.Maps, null);
                    }
                    else if (m.ContractSummaryType == EOsfContractSummaryType.DiscountDynamicOptionSelected
                        || m.ContractSummaryType == EOsfContractSummaryType.DiscountDynamicOptionSelectedLeaveAsOption)
                    {
                        bool inOptions = product.Options != null && product.Options.Select(x => x.OsfKey).ToList().Contains(m.SourceId);

                        // not in the options list and type needs to be selected
                        if ((m.ContractSummaryType == EOsfContractSummaryType.DiscountDynamicOptionSelected || m.ContractSummaryType == EOsfContractSummaryType.DiscountDynamicOptionSelectedLeaveAsOption)
                            && !inOptions)
                        {
                            continue;
                        }

                        this.ApplyDiscount(container, csOrder, csProduct.Key, m, this.containerCache.Maps, product);
                    }
                }
                catch (Exception e)
                {
                    System.Diagnostics.Trace.WriteLine(e);

                    throw new EasyException(ErrorCodes.Container.Osf.OsfPropertyMapFailed, m.SourceId + "=>" + m.TargetId);
                }
            }

            var mapsL2 = this.containerCache.Maps.Where(x => x.ContractSummaryType == EOsfContractSummaryType.ApplyPeriodShiftFromSource).ToList();

            foreach (var m in mapsL2)
            {
                if (m.ContractSummaryType == EOsfContractSummaryType.ApplyPeriodShiftFromSource)
                {
                    this.ApplyShift(csOrder, csProduct.Key, m);
                }
            }
        }

        /// <summary>
        /// Filters maps which are applicable to the product and its hw and options
        /// </summary>
        /// <param name="parent"></param>
        /// <returns></returns>
        List<OsfPropertyMap> FilterMaps(ProductDTO parent, string brand)
        {
            return this.containerCache.Maps;
            var dynamickeys = new Tuple<string, string>("dynamic", "d");

            Func<List<OsfPropertyMap>, List<OsfPropertyMap>> fseekTarget = null;
            fseekTarget = x =>
                this.containerCache.Maps
                    .Where(pc => pc.TargetId == x.First().SourceId)
                    .ToList();

            Func<List<OsfPropertyMap>, List<OsfPropertyMap>> fseekSourse = null;
            fseekSourse = x =>
                this.containerCache.Maps
                    .Where(pc => pc.SourceId == x.First().TargetId)
                    .ToList();

            Func<List<OsfPropertyMap>, List<OsfPropertyMap>> fseek = null;

            //0-Target;1-Source;
            Func<int, List<OsfPropertyMap>, List<OsfPropertyMap>> frecur = null;
            frecur = (direction, x) =>
            {
                var mnp = new List<OsfPropertyMap>();
                fseek = (direction == 0 ? fseekTarget : fseekSourse);
                //x.ForEach(y => Console.WriteLine($"{y.TargetId}/{y.SourceId}"));
                while (x.Count != 0)
                {
                    x = fseek(x);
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

            if (brand == BrandKeys.Vodafone)//for hardware and product together in osfPropertyMaps
            {
                var keyPH = parent.OsfKey + parent.Hardware.First().OsfKey;
                listP.First().OsfKey = keyPH;
                var j = (from m in this.containerCache.Maps
                         join p in listP on m.TargetId equals p.OsfKey into g_p
                         from result_p in g_p.DefaultIfEmpty()
                         join o in parent.Options on m.TargetId equals o.OsfKey into g_o
                         from result_o in g_o.DefaultIfEmpty()
                         join oo in parent.Options on m.SourceId equals oo.OsfKey into g_oo //for dynamic joins on product
                         from result_oo in g_oo.DefaultIfEmpty()
                         where
                          (m.TargetId != null || m.SourceId != null)
                          &&
                          (result_p != null || result_o != null || result_oo != null)

                         select new
                         {
                             maps = m,
                             Pr = (result_p != null ? frecur(0, new List<OsfPropertyMap>() { m }) : null),
                             OpTarget = (result_o != null ? frecur(0, new List<OsfPropertyMap>() { m }) : null),
                             OpSource = (result_oo != null ? frecur(1, new List<OsfPropertyMap>() { m }) : null),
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
                var opSource_DtoRecursive = j.Where(x => x.OpSource != null).SelectMany(s => s.OpSource).ToList();
                var opTarget_ProductRecursive = j.Where(x => x.Pr != null).SelectMany(s => s.Pr).ToList();
                maps.AddRange(opTarget_DtoRecursive);
                maps.AddRange(opSource_DtoRecursive);
                maps.AddRange(opTarget_ProductRecursive);
                return maps;
            }
            else
            {

                var j = (from m in this.containerCache.Maps
                         join p in listP on m.TargetId equals p.OsfKey into g_p
                         from result_p in g_p.DefaultIfEmpty()
                         join h in parent.Hardware on m.TargetId equals h.OsfKey into g_h
                         from result_h in g_h.DefaultIfEmpty()
                         join ho in parent.Hardware.SelectMany(x => x.Options) on m.TargetId equals ho.OsfKey into g_ho
                         from result_ho in g_ho.DefaultIfEmpty()
                         join hoo in parent.Hardware.SelectMany(x => x.Options) on m.SourceId equals hoo.OsfKey into g_hoo
                         from result_hoo in g_hoo.DefaultIfEmpty()
                         join o in parent.Options on m.TargetId equals o.OsfKey into g_o
                         from result_o in g_o.DefaultIfEmpty()
                         join oo in parent.Options on m.SourceId equals oo.OsfKey into g_oo //for dynamic joins on product
                         from result_oo in g_oo.DefaultIfEmpty()
                         where
                         (m.TargetId != null || m.SourceId != null)
                         &&
                         (result_p != null || result_h != null || result_ho != null || result_hoo != null || result_o != null || result_oo != null)
                         select new
                         {
                             maps = m,
                             //Product/option
                             Pr = (result_p != null ? frecur(0, new List<OsfPropertyMap>() { m }) : null),
                             OpPrTarget = (result_o != null ? frecur(0, new List<OsfPropertyMap>() { m }) : null),
                             OpPrSource = (result_oo != null ? frecur(1, new List<OsfPropertyMap>() { m }) : null),
                             //Hardware/option
                             Hws = result_h,
                             Hw = (result_h != null ? frecur(0, new List<OsfPropertyMap>() { m }) : null),
                             OpHwTarget = (result_ho != null ? frecur(0, new List<OsfPropertyMap>() { m }) : null),
                             OpHwSource = (result_hoo != null ? frecur(1, new List<OsfPropertyMap>() { m }) : null),
                         })
                         .ToList();

                //dynamic option over product
                var dynamicProduct = j.Where(x => x.OpPrSource != null && x.maps.TargetId.Contains(dynamickeys.Item2))
                    .Select(c =>
                    {
                        c.maps.TargetId = c.maps.SourceId + c.maps.TargetId;
                        c.maps.SourceId = j.Where(x => x.Pr != null).Select(x => x.maps.TargetId).FirstOrDefault();
                        return c;
                    }).ToList();

                //dynamic option over hardware- with many Hardwares 
                var dh = j.Where(x => x.OpHwSource != null && x.maps.TargetId.Contains(dynamickeys.Item2))
                    .ToList();
                if (dh.Count() > 0)
                {
                    var dhl = j.Where(x => x.Hw != null).Select(x => x.Hws);
                    var dynamicHw = (from dhw in dh.Select(x => x.maps)
                                     join dohw in dhl.SelectMany(x => x.Options)
                                     on dhw.SourceId equals dohw.OsfKey
                                     select new
                                     {
                                         maps = dhw,
                                         TargetId = dhw.SourceId + dhw.TargetId,
                                         SourceId = dhl.FirstOrDefault(x => x.Options.Contains(dohw)).OsfKey
                                     }).ToList();

                    var dynamicHarware = dynamicHw.Select(c =>
                    {
                        c.maps.TargetId = c.TargetId;
                        c.maps.SourceId = c.SourceId;
                        return c;
                    }).ToList();
                }

                var maps = j.Select(s => s.maps).ToList();
                var opPrTarget_DtoRecursive = j.Where(x => x.OpPrTarget != null).SelectMany(s => s.OpPrTarget).ToList();
                var opPrSource_DtoRecursive = j.Where(x => x.OpPrSource != null).SelectMany(s => s.OpPrSource).ToList();
                var opPrTarget_ProductRecursive = j.Where(x => x.Pr != null).SelectMany(s => s.Pr).ToList();
                maps.AddRange(opPrTarget_DtoRecursive);
                maps.AddRange(opPrSource_DtoRecursive);
                maps.AddRange(opPrTarget_ProductRecursive);

                var opHwTarget_DtoRecursive = j.Where(x => x.OpHwTarget != null).SelectMany(s => s.OpHwTarget).ToList();
                var opHwSource_DtoRecursive = j.Where(x => x.OpHwSource != null).SelectMany(s => s.OpHwSource).ToList();
                var opHwTarget_ProductRecursive = j.Where(x => x.Hw != null).SelectMany(s => s.Hw).ToList();
                maps.AddRange(opHwTarget_DtoRecursive);
                maps.AddRange(opHwSource_DtoRecursive);
                maps.AddRange(opHwTarget_ProductRecursive);
                return maps;
            }
        }

        /// <summary>
        /// Will move all child options to the product main options array
        /// </summary>
        /// <param name="type"></param>
        /// <param name="product"></param>
        /// <param name="options"></param>
        private void ApplySelection(EOsfContainerType type,
            ProductDTO product,
            IEnumerable<OptionDTO> options) {
            if (type != EOsfContainerType.Cable)
                return;

            if (options != null && options.Count() > 0)
            {
                for (int i = 0; i < options.Count(); i++)
                {
                    var o = options.ElementAt(i);

                    if (!product.Options.Select(x => x.Id).ToList().Contains(o.Id))
                    {
                        product.Options.Add(new OptionDTO() { 
                            Id = o.Id,
                            OsfKey = o.OsfKey,
                            BrandId = o.BrandId
                        });
                    }

                    if (o.children != null && o.children.Count() > 0)
                    {
                        this.ApplySelection(type, product, o.children);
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
                    System.Diagnostics.Trace.WriteLine("Current:" + property.Name);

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
            if(source is IOsfTariff)
                this.ApplySlidingPrices(source.PriceInfo, source.PricesOriginal);
            else 
                this.ApplySlidingPrices(source.PriceInfo, source.Prices);
        }

        private async Task AddOptionToTarget(IOsfContainer container,
            IOsfOrder order,
            IOsfProduct product,
            OsfPropertyMap map)
        {
            var source = this.pcatService.GetProductAsync(map.SourceId).Result;
            var target = this.pcatService.GetProductAsync(map.TargetId).Result;

            // 2021-12-13 sm if virtual then use the virtualId to find
            var inBasket = map.TargetId.IndexOf("!") > 0 ? order.Find(product.Key, map.TargetId) : order.Find(product.Key, target.Sku);

            var csOption = this.InitializeOption(container);

            if (inBasket != null)
            {
                var option = new OptionDTO()
                { 
                    OsfKey = map.SourceId
                };

                await csOption.ApplyPcat(0, order, option, this.pcatService, product.MinimumRuntime.Runtime, null, true, container);

                product.AddOption(csOption);

                this.result.DebugInformation.Add($"AddOptionToTarget {map.SourceId} to {map.TargetId}");
            }
        }

        private void ApplyOrderTotals(IOsfOrder target)
        {
            target.Totals = new PriceInfoType();

            var totals = GetTotals(target);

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
                    p.PriceInfo.OneTimeTotalIncTax = null;

                var options = p.GetOptions();

                if(options != null)
                    foreach (var o in options)
                    {
                        pa.Add(o.Prices);

                        if (o.PriceInfo != null && o.PriceInfo.OneTimeTotalIncTax.HasValue && o.PriceInfo.OneTimeTotalIncTax == 0)
                            o.PriceInfo.OneTimeTotalIncTax = null;

                        // 2021-12-05 sm if the sum of all months equals 0 then remove them
                        // 2021-12-08 sm but if not explicity set to monthly
                        if (o.Prices != null && o.Prices.TotalForPeriod == 0 && o.PriceInfo.Type != EPriceType.Monthly)
                            o.PriceInfo.SlidingPrice = null;

                        // 2021-12-06 sm 
                        if (o.PriceInfo != null && o.PriceInfo.OneTimeTotalIncTax == null && o.PriceInfo.SlidingPrice == null)
                        {
                            o.PriceInfo.OneTimeTotalIncTax = 0;
                        }
                    }

                var hw = target.GetHardware();

                if (hw != null)
                    foreach(var h in hw)
                    {
                        pa.Add(h.Prices);

                        if (h.PriceInfo != null && h.PriceInfo.OneTimeTotalIncTax.HasValue && h.PriceInfo.OneTimeTotalIncTax == 0)
                            h.PriceInfo.OneTimeTotalIncTax = null;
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
                foreach(var f in fees)
                {
                    res += f.Price;
                }
            }

            foreach (var p in target.GetProducts())
            {
                res += p.PriceInfo.OneTimeTotalIncTax.HasValue ? p.PriceInfo.OneTimeTotalIncTax.Value : 0;

                var options = p.GetOptions();

                if (options != null)
                    foreach (var o in options)
                    {
                        res += o.PriceInfo.OneTimeTotalIncTax.HasValue ? o.PriceInfo.OneTimeTotalIncTax.Value : 0;
                    }

                var hw = target.GetHardware();

                if (hw != null)
                    foreach (var h in hw)
                        res += h.PriceInfo.OneTimeTotalIncTax.HasValue ? h.PriceInfo.OneTimeTotalIncTax.Value : 0;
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
            {
                throw new EasyException(ErrorCodes.Container.Osf.OsfMapsNull);
            }

            var map = this.containerCache.Maps.Where(x => x.TargetId == targetId && x.SourceId == sourceId).FirstOrDefault();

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

        private void ApplyShift(IOsfOrder order,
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
            for (int i = 0; i < shifting; i++)
            {
                target.Prices.Values[i] = 0;
            }
        }

        private void ApplyPrice(IOsfOrder order,
            string productKey,
            OsfPropertyMap map)
        {
            var target = order.Find(productKey, map.TargetId);

            //tyarget not found - probably not booked at all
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

        private void ApplyBandwidth(IOsfContainer container,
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
                            UpMax = source.BandwidthUpMax,
                            DownMax = source.BandwidthDownMax,
                            Unit = (BandwidthUnitType) Enum.Parse(typeof(BandwidthUnitType), source.BandwidthUnit),
                            ThrottleUpMax = source.BandwidthUpMax,
                            ThrottleDownMax = source.ThrottleDownMax,
                            ThrottleUnit = (BandwidthUnitType)Enum.Parse(typeof(BandwidthUnitType), source.ThrottleUnit)
                        });
                    }
                    else
                    {
                        i.SetBandwidth(new OsfBandWidth()
                        {
                            UpMin = source.BandwidthUpMin,
                            UpMax = source.BandwidthUpMax,
                            UpAvg = source.BandwidthUpAvg,
                            DownMin = source.BandwidthDownMin,
                            DownMax = source.BandwidthDownMax,
                            DownAvg = source.BandwidthDownAvg,
                        });
                    }
                }
            }
        }

        private void ApplyFee(IOsfOrder order,
         string productKey,
         OsfPropertyMap map)
        {

            var target = order.Find(productKey, map.TargetId);

            if (target != null)
            {
                var source = this.pcatService.GetProductAsync(map.SourceId).Result;
                order.AddFee(new OsfFee()
                {
                    Name = source.Name,
                    Price = source.Price
                });

                result.DebugInformation.Add($"Fee applied {map.SourceId} -> {map.TargetId} with value {source.Price}");
            }
        }

        public void AddHardwareOption(IOsfContainer container,
            IOsfOrder order,
            string productKey,
            OsfPropertyMap map) { 
        }

        private void ApplyDiscount(IOsfContainer container,
            IOsfOrder order,
            string productKey,
            OsfPropertyMap map,
            List<OsfPropertyMap> hardwareMaps,
            ProductDTO product)
        {
            Domain.PCat.Product sourcePcat, targetPcat;

            var target = order.Find(productKey, map.TargetId);

            if (    map.ContractSummaryType == EOsfContractSummaryType.DiscountDynamicOptionSelected
                ||  map.ContractSummaryType == EOsfContractSummaryType.DiscountDynamicOptionSelectedLeaveAsOption)
            {
                string dyamaicKey = $"{map.SourceId}{map.TargetId}{productKey}";

                sourcePcat = this.pcatService.GetProductAsync(dyamaicKey).Result;

                target = order.Find(productKey, productKey);

                targetPcat = this.pcatService.GetProductAsync(productKey).Result;

                // remove the option from the list, its now available as disscount
                var p = order.Find(productKey, productKey) as IOsfProduct;
                p.RemoveOption(map.SourceId);

                // try to find an hardware related to it
                if(hardwareMaps != null && product != null)
                {
                    var hw = hardwareMaps.Where(x => x.TargetId == map.SourceId && x.ContractSummaryType == EOsfContractSummaryType.HardwareNonDiscount).FirstOrDefault();
                    if (hw != null)
                    {
                        var prod = order.GetProducts().ToList();
                        var pcat = this.pcatService.GetProductAsync(hw.SourceId).Result;
                        var epm = this.containerCache.Hardware
                            .Where(x => x.Id == product.Hardware[0].Id)
                            .FirstOrDefault();

                        if (pcat != null && prod.Count() > 0)
                        {
                            var option = this.InitializeOption(container);

                            option.Name = pcat.DisplayNameCommunication;
                            option.TechType = dyamaicKey;
                            option.Prices = new PriceArray(prod[0].MinimumRuntime.Runtime);

                            if(pcat.SlidingCalculator.IsNumeric())
                                for (int i = 0; i < int.Parse(pcat.SlidingCalculator); i++)
                                {
                                    option.Prices.Values[i] = ((decimal) epm.MonthlyFee.Price) / 100;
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
                (new DiscountMapper(this.result, container.GetContainerType())).Apply(map, order, target, targetPcat, sourcePcat);
            }

            this.result.DebugInformation.Add($"Apply discount change from {map.SourceId} to {map.TargetId}");
        }
    }

    public class DiscountMapper
    {
        EOsfContainerType type;

        int period;

        decimal value;

        ContractSummaryModel model;

        bool isPercent;
        bool isSliding;

        public DiscountMapper(ContractSummaryModel model,
            EOsfContainerType type)
        {
            this.model = model;
            this.type = type;
        }

        void Prepare(Domain.PCat.Product target, Domain.PCat.Product source) {
            if (!string.IsNullOrEmpty(source.SlidingCalculator))
            {
                if (!source.SlidingCalculator.ToString().IsNumeric())
                    throw new EasyException(ErrorCodes.Container.Osf.OsfPcatValue,
                        string.Format("SlidingCalculator not nummeric:=>{0}", source.SlidingCalculator.ToString()));

                this.period = int.Parse(source.SlidingCalculator);

                this.isSliding = true;
            }
            else
            {
                this.period = source.DiscountPeriodAmount;
            }

            if (this.period == 0)
                this.period = target.InitialPeriod;

            if (string.IsNullOrEmpty(source.MafDiscountPercent) && source.MafDiscountPercent != "0")
            {
                // 2021-12 vf allways positive
                this.value = Math.Abs(source.MafDiscount);
            }
            else
            {
                this.isPercent = true;

                if (!source.MafDiscountPercent.ToString().IsNumeric())
                    throw new EasyException(ErrorCodes.Container.Osf.OsfPcatValue,
                        string.Format("MafDiscountPercent not nummeric:=>{0}", source.MafDiscountPercent.ToString()));

                this.value = decimal.Parse(source.MafDiscountPercent);
            }
        }

        public void Apply(OsfPropertyMap map,
            IOsfOrder order,
            IOsfWithPrice receiver,
            Domain.PCat.Product target,
            Domain.PCat.Product source)
        {
            this.Prepare(target, source);

            // 2021-12-13 sm,js,ng - hürth - if period 0 then hard on 24, DSL Gigakombi discount
            if (this.period == 0)
            {
                period = 24;
            }

            for (int i = 0; i < period; i++)
            {
                if (this.isPercent)
                {
                    receiver.Prices.Values[i] = receiver.Prices.Values[i] - receiver.Prices.Values[i] * Math.Abs(this.value) / 100;
                    model.DebugInformation.Add($"Apply percent from {source.Sku} on {target.Sku} with {this.value} % for period {i}");
                }
                else
                {
                    receiver.Prices.Values[i] = receiver.Prices.Values[i] - this.value;
                    model.DebugInformation.Add($"Apply value from {source.Sku} on {target.Sku} with {this.value} for period {i}");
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
                    EndMonth = period.ToString(),
                    MonthlyPriceIncTax = -price
                });
            }
            else
            {
                priceInfo.AddSliding(new SlidingPriceType()
                {
                    StartingMonth = 1.ToString(),
                    MonthlyPriceIncTax = this.value
                });
            }

            if (map.ContractSummaryType == EOsfContractSummaryType.DiscountDynamicOptionSelected)
            {
                order.AddDiscount(new OsfDiscount
                {
                    Name = source.Name,
                    PriceInfo = priceInfo
                });
            }
            else if (map.ContractSummaryType == EOsfContractSummaryType.DiscountDynamicOptionSelectedLeaveAsOption)
            {
                //readd discoutn as option
                var p = order.GetProducts().First() as IOsfProduct;

                priceInfo.Type = EPriceType.Monthly;
                p.AddOption(new MobileProductType()
                {
                    TechType = source.Sku,
                    Name = source.Name,
                    Feature = new string[] { Light.Easy.Domain.Common.Extensions.StringExtensions.StripHTML(source.ServiceDescription) },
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
            IOsfContainer container = null)
        {
            string osfKey = null;

            if (osf.GetType() == typeof(string))
                osfKey = osf.ToString();
            else
            {
                var osfObject = osf as IHasOsfKey;

                if (string.IsNullOrEmpty(osfObject.OsfKey))
                {
                    throw new EasyException(ErrorCodes.Container.Osf.OsfKeyMissing, string.Format("Item {0}", osfObject.Id));
                }
                else
                    osfKey = osfObject.OsfKey;
            }

            var pcat = await pcatService.GetProductAsync(osfKey);

            if (pcat == null) // for now  if not in pcat do not include 
            {
                //throw new EasyException(ErrorCodes.Container.Osf.OsfLoadPCatProduct);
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
                    if (container.GetContainerType() == EOsfContainerType.Mobile)
                    {
                        i.CancellationPeriod = new RuntimeType(pcat.CancellationPeriodMobile, pcat.CancellationPeriodMobileUnit);

                        i.MinimumRuntime = new RuntimeType(pcat.InitialPeriod, pcat.CancellationPeriodMobileUnit);

                        i.AutomaticProlongation = new RuntimeType(pcat.AdditionalPeriod, pcat.CancellationPeriodMobileUnit);

                        i.Prices = new PriceArray(i.MinimumRuntime.Runtime, pcat.Maf);
                        i.PricesOriginal = new PriceArray(i.MinimumRuntime.Runtime, pcat.Maf);

                        i.SetBandwidth(new OsfBandWidth()
                        {
                            UpMax = pcat.BandwidthUpMax,
                            DownMax = pcat.BandwidthDownMax,
                            Unit = (BandwidthUnitType)Enum.Parse(typeof(BandwidthUnitType), pcat.BandwidthUnit.Replace("/", "")),
                            ThrottleUpMax = pcat.BandwidthUpMax,
                            ThrottleDownMax = pcat.ThrottleDownMax,
                            ThrottleUnit = (BandwidthUnitType)Enum.Parse(typeof(BandwidthUnitType), pcat.ThrottleUnit.Replace("/", ""))
                        });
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

                            i.AutomaticProlongation = new RuntimeType(int.Parse(pcat.ProlongationPeriodCable), pcat.ProlongationPeriodCableUnit);

                            i.CancellationPeriod = new RuntimeType()
                            {
                                Amount = pcat.CancellationPeriodCable,
                                PeriodType = (RuntimeTypePeriodType)Enum.Parse(typeof(RuntimeTypePeriodType), pcat.CancellationPeriodCableUnit)
                            };
                        }
                        catch { }

                        // for cable we add sliding prices fomr other source
                        ContractSummaryExtensions.AddMapOverwritePrice(pcat, i, i as IOsfWithPrice);
                    }

                    i.PriceInfo = new PriceInfoType()
                    {
                        // ToDo: [cs - sm] - check SET to null
                        OneTimeTotalIncTax = pcat.Price
                    };

                    if (orderDTO != null && container.GetContainerType() == EOsfContainerType.Mobile)
                    {
                        i.TechType = osfKey;
                    }
                    else
                    {
                        i.TechType = orderDTO.Selection.Children[index].Id;
                    }

                }
                else if (item is IOsfOption && isService)
                {
                    var i = item as IOsfOption;

                    if (orderDTO != null)
                    {
                        i.TechType = osfKey;

                        //i.Feature = pcat.DisplayNameInventory != null ? pcat.DisplayNameInventory.Split(',').ToList().Select(x => x.Trim()).ToArray() : null;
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
                            (new PriceMapper()).Apply(pcat, item);
                    }
                }
            }
        }


        /// <summary>
        /// will overwrite the prices for cable depending ont specified fields in pcat
        /// </summary>
        /// <param name="pcat"></param>
        /// <param name="item"></param>
        static void AddMapOverwritePrice(Domain.PCat.Product pcat, IOsfProduct product, IOsfWithPrice target)
        {
            try
            {
                //if (item.DynamicMaps == null)
                //    item.DynamicMaps = new List<OsfPropertyMap>();

                //var map = new OsfPropertyMap()
                //{
                //    ContractSummaryType = EOsfContractSummaryType.OverwritePrice,
                //    TargetId = item.Key
                //};

                var months = pcat.PriceSliding.Split(':').Select(x => string.IsNullOrEmpty(x) ? 0 : int.Parse(x)).ToArray();

                var prices = pcat.PriceRepeated.Split(':').Select(x => string.IsNullOrEmpty(x) ? 0 : ParsePCatNumber(x)).ToArray();

                PriceArray arr = new PriceArray(int.Parse(product.MinimumRuntime.Amount));

                Func<int, int> getIndex = (check) =>
                {
                    for(int i = 0; i < months.Length; i++)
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
                    //arr.Values[i] = prices[j];
                }
            }
            catch
            {
                // Todo: add log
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
        public void Apply(Domain.PCat.Product pcat,
            object item)
        {
            if (item is IOsfOption)
            {
                this.ApplyOption(item as IOsfOption, pcat);
            }
        }

        void InitOnetime(IOsfWithPrice item)
        {
            if (item.PriceInfo == null)
                item.PriceInfo = new PriceInfoType()
                {
                    Type = EPriceType.OneTime
                };
        }

        void InitMonthly(IOsfWithPrice item, int period)
        {
            if (item.PriceInfo == null)
                item.PriceInfo = new PriceInfoType()
                {
                    Type = EPriceType.Monthly,

                };

            if (item.Prices == null)
                item.Prices = new PriceArray(period);
        }

        void ApplyOption(IOsfOption option, Domain.PCat.Product pcat)
        {
            if (pcat.IsOptionDiscountSliding)
            {
                this.InitMonthly(option as IOsfWithPrice, pcat.SlidingCalculatorNumber);
                ApplyOptionDiscountMonthly(option, pcat);
            }
        }

        void ApplyOptionDiscountMonthly(IOsfWithPrice option, Domain.PCat.Product pcat)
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
        VE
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
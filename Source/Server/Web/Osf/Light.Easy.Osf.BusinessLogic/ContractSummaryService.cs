namespace Light.Easy.Osf.BusinessLogic
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Selections;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.BusinessLogic.Models;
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
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Reflection;
    using System.Text;
    using System.Threading.Tasks;
    using System.Xml;
    using System.Xml.Serialization;
    using static Light.Easy.Domain.Common.Constants;

    internal class ContractSummaryService : IContractSummaryService
    {
        const string easyPortal = "EASYPORTAL";

        private readonly ICache cache;
        private readonly IPCatService pcatService;
        private readonly ILigService ligService;

        private readonly IHttpHelperService httpHelperService;

        private ContainerCache containerCache;

        private IEnumerable<ProductDTO> basket;

        private OperationContext context;
        private ContractSummaryModel result = new ContractSummaryModel();
        private readonly ILogger logger;
        private readonly OsfSettings settings;

        public ContractSummaryService(IPCatService pcatService, ICache cache, ILigService ligService, ILogger<ContractSummaryService> logger, IHttpHelperService httpHelperService, IOptionsMonitor<OsfSettings> settings)
        {
            this.pcatService = pcatService ?? throw new ArgumentNullException(nameof(pcatService));
            this.cache = cache;
            this.ligService = ligService;
            this.logger = logger;
            this.httpHelperService = httpHelperService;
            this.containerCache = new ContainerCache(this.cache);
            this.settings = settings.CurrentValue ?? throw new ArgumentNullException(nameof(settings));
        }

        public async Task<object> Process(OperationContext context, bool sendToLig)
        {
            var result = (await this.Prepare(context)) as ContractSummaryModel;

            if (sendToLig)
            {
                var data = await this.ligService.SendDocument(result);

                // TODO LIG await this.cache.SetObjectAsync(new ContractSummaryCache(data.ContractId, context));

                result.Lig = data;
            }

            return result;
        }

        public async Task<object> Prepare(OperationContext context)
        {
            this.context = context;

            var process = context.Model as ProcessDTO;
            List<IEnumerable<ProductDTO>> multiBasketForCrosseling = new List<IEnumerable<ProductDTO>>();

            this.result.cs = new cs()
            {
                ContractSummaryId = process.Id.ToString()

            };

            if (process.eEasy3LogicalBusinessCasesForCS == Easy.Domain.Common.Enums.EEasy3LogicalBusinessCasesForCS.contractExtensionWithCurrentTariff)
            {
                var productInventory = await this.LoadCustomerFromCustomerSearchAndInstallBase(process.Customer);
                process = MapInfoForTheBookedContract(productInventory, process);
            }
            else if (process.eEasy3LogicalBusinessCasesForCS == Easy.Domain.Common.Enums.EEasy3LogicalBusinessCasesForCS.contractExtensionWithNewTariff)
            {
                // call isntallbase again but mark only the services and add the new ones obviously the product sub will not be there 
                // mark services only from installbase if the user deselected one of them - remove it 
                // add the services the user have decided to add on his own too by the ui
                //  in this case the booked  services will not be there , but new ones selected from user will be 
                var productInventory = await this.LoadCustomerFromCustomerSearchAndInstallBase(process.Customer);
                if (productInventory.products.Count > 0)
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
            else if (process.eEasy3LogicalBusinessCasesForCS == Easy.Domain.Common.Enums.EEasy3LogicalBusinessCasesForCS.vodafoneBookService)
            {
                //PRocessdto with one orderdto
                // inside we will have product sub booked services PLUS services the user added
                // call customersearch installbase NO GIGAKOMBI

            }
            else if (process.eEasy3LogicalBusinessCasesForCS == Easy.Domain.Common.Enums.EEasy3LogicalBusinessCasesForCS.crosseling)
            {
                var productInventory = await this.LoadCustomerFromCustomerSearchAndInstallBase(process.Customer); // responsible only for the bookedContract
                process = MapInfoForTheBookedContract(productInventory, process);


                //this.svetlsmethodfor GK()// load the basket here only in crosseling for each elements
                // later when we reach the step in before this.Process only in crosseling substide the  corresponsing basket
                // if VF and DSL
                // call vf basket, call dsl basket(load osfkeys from epm needed for GK)
                // call GK endpoint here , if from the response we have more services that needs to be added , add them directly as OptionDTO to the needed basket

              
                for (int i = 0; i < process.Orders.Count; i++)
                {
                    var el = process.Orders[i];

                    List<ProductDTO> basketFromEPM = this.LoadBasket(el);
                    basketFromEPM[0].ActivationType = el.ActivationType; //even if 2 products activationtype is the same 
                    basketFromEPM[0].BrandKey = el.BrandId; //even if 2 products brand is the same 
                    basketFromEPM[0].Index = i;

                    multiBasketForCrosseling.Add(basketFromEPM);
                }


                var responseGK = await this.LoadGigakombiEligibility(process.Customer, multiBasketForCrosseling);

            }


            var indexOrder = -1;
            foreach (var order in process.Orders)
            {
                indexOrder++;
                var container = this.InitializeContainer(order);

                // v.g. this step will now happen here (used to be within Process) in crosseling when we can do a GK in order to do the GK req we need the mapped osfkeys from
                //both epm and installbase
                if(process.eEasy3LogicalBusinessCasesForCS == EEasy3LogicalBusinessCasesForCS.crosseling)
                {
                    var foundBasket = multiBasketForCrosseling.FirstOrDefault(x => x.ToList()[0].Index == indexOrder);
                    this.basket = foundBasket;
                }
                else
                {
                    this.basket = this.LoadBasket(order);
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

        void ConfigureCommunication(ContractSummaryModel data, ProcessDTO process)
        {
            // in the first version we support only single order
            var order = process.Orders.First();
            var product = this.basket.Where(x => x.Id == order.Selection.Children[0].Id).First();

            data.communicationConfiguration = new KommunikationsKonfiguration()
            {
                kommunikationsZeitpunkt = DateTime.Now,
                dokumentenFormat = DokumentenFormat.letter,
                Item = KommunikationsArt.esb,
                //mandant = Mandant.KD,
                //useCase = "CableCS",
                archiv = false, //ToDo: <!-->var: Bei der erstellen der CS auf "false" setzen, wenn der Auftrag erfolgreich durchgegangen ist auf "true" <!-->  
                kommunikationDurchfuehren = true,
                quellenId = ContractSummaryService.easyPortal,
                auftraggeber = ContractSummaryService.easyPortal,
                externeId = order.Id.ToString(),
                kostenTraeger = ContractSummaryService.easyPortal,
                suppressionBestaetigeVersandEvent = false
            };

            if (order.BrandId == BrandKeys.Vodafone && product.CreditDebitType == Easy.Domain.Common.Enums.ECreditDebitType.postpaid)
            {
                data.communicationConfiguration.mandant = Mandant.MMC;
            }
            else if (order.BrandId == BrandKeys.Vodafone && product.CreditDebitType == Easy.Domain.Common.Enums.ECreditDebitType.prepaid)
            {
                data.communicationConfiguration.mandant = Mandant.MMO;
            }
            else if (order.BrandId == BrandKeys.Dsl)
            {
                data.communicationConfiguration.mandant = Mandant.A;
            }
            else
            {
                data.communicationConfiguration.mandant = Mandant.KD;
            }

            data.communicationOrder = new KommunikationsAuftrag()
            {
                version = "01.00",
                applikationsId = ContractSummaryService.easyPortal,
                MasterData = new MasterData()
                {
                    Identification = new IdentificationType() { DocumentType = "3100_Gen_ContractSummary" },
                    DispatchInfo = new DispatchInfoType()
                    {
                        Receiver = new DispatchInfoTypeReceiver()
                        {
                            Kundennummer = "000000000", //for BNT allways Zeros
                            //KundennummerArt = "VKD",
                            //Kundenklasse = "KDR",
                            Sprache = DispatchInfoTypeReceiverSprache.ger,
                            ItemsElementName = new LigReference.ItemsChoiceType[] { LigReference.ItemsChoiceType.Anrede, LigReference.ItemsChoiceType.Nachname },
                            Items = new string[] { string.Empty, order.Customer == null ? process.Customer.Surname : order.Customer.Surname },
                            Ort = order.Customer == null ? process.Customer.Address.City : order.Customer.Address.City,
                        },
                        Briefdatum = DateTime.Now.Date,
                    },
                },
                Inhalt = new Inhalt() { mitRueckantwort = false },
            };

            this.ApplyCustomerType(data.communicationOrder, order);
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

        List<ProductDTO> LoadBasket(OrderDTO order)
        {
            try
            {
                var epm = ContainerContext.Current.Configuration.Global.Containers.Where(x => x.Key == Containers.EPM).FirstOrDefault();

                if (epm == null)
                {
                    this.logger.LogWarning("Epm container not found");
                }

                order.Selection.BrandKey = order.BrandId;
                order.Selection.ActivationType = order.ActivationType;
                

                var basketResponse = NetHelper.Run(new NetRequest()
                {
                    Method = HttpMethod.Post,
                    Url = NetPath.Combine(epm.Url, "product/basket"),
                    Headers = new Dictionary<string, string>
                {
                    {Constants.HttpHeaders.Authorization, $"{AuthTypes.Bearer} {this.context.Principal.GetToken()}"}
                },
                    Data = order.Selection
                });

                if (basketResponse.StatusCode == HttpStatusCode.OK)
                {
                    return JsonConvert.DeserializeObject<List<ProductDTO>>(basketResponse.Raw);
                }
            }
            catch (Exception ex)
            {
                this.logger.LogError($"Cannot load basket: {ex}");
                throw new EasyException(ErrorCodes.Container.Osf.OsfLoadBasket, ex);
            }

            return null;
        }

        async Task LoadOsf(List<OrderDTO> orders)
        {
            try
            {
                //take customer information from default order - main contract
                var order = orders.Where(x => x.ActivationType == Easy.Domain.Common.Enums.EActivationType.actDefault).First();
                var orderUpdate = orders.Where(x => x.ActivationType == Easy.Domain.Common.Enums.EActivationType.updateContract).First();//only one order with 8

                //var osf = ContainerContext.Current.Configuration.Global.Containers.Where(x => x.Key == Containers.OSF).FirstOrDefault();
                CustomerRequestModel modelCS = new CustomerRequestModel()
                {
                    phoneNumber = order.Customer?.Contracts[0]?.Msisdn, //order.Customer?.MobilePhone?.ToString(),
                    givenName = order.Customer?.Firstname?.ToString(),
                    familyName = order.Customer?.Surname?.ToString(),
                    city = order.Customer?.Address?.City?.ToString(),
                    postalCode = order.Customer?.Address?.Zip?.ToString(),
                    birthDate = order.Customer?.Birthday?.ToString("yyyy-MM-dd"),
                    correlationId = "123456789",//new Guid().ToString(),
                    originator = "easyportal",
                };

                InstalledBaseRequestModel modelIB = new InstalledBaseRequestModel()
                {
                    correlationId = "123456789", //new Guid().ToString(),
                    originator = "easyportal",
                };

                var processedEndPoint = 0;

                var endPoint = "/search";
                var resp = await this.httpHelperService.MakeRequest<CustomerResponseModel>(modelCS, settings.CustomerSearch, endPoint);
                if (resp.Ok)
                {
                    CustomerResponseModel respModel = JsonConvert.DeserializeObject<CustomerResponseModel>(resp.Data.ToString());
                    var contractMedium = respModel.customers?.First()?.contactMedium.First();
                    if (contractMedium != null)
                    {
                        var orderCustomer = order.Customer;
                        if (contractMedium.mediumType == nameof(orderCustomer.Address))
                        {
                            orderCustomer.Address.Id = contractMedium.characteristic?.ToList().Select(x => x.id).First();
                            orderCustomer.CustomerId = respModel.customers?.First().id;
                            processedEndPoint = 1;

                        }
                    }
                }

                if (processedEndPoint == 1)
                {
                    endPoint = "/installedbase";
                    modelIB.osfCustomerId = order.Customer.CustomerId;
                    var respIB = await this.httpHelperService.MakeRequest<Stream>(modelIB, settings.InstalledBase, endPoint);
                    if (respIB.Ok)
                    {
                        StreamReader reader = new StreamReader(respIB.Data as Stream);
                        string json = reader.ReadToEnd();
                        var respModel = JsonConvert.DeserializeObject<InstalledBaseResponseModel>(json);

                        var productInventory = respModel.productInventory.ToList()?.First();
                        var partyId = respModel.productInventory.ToList()?.First().partyId;
                        // put in cash whole whole productInventory

                        var selection = orderUpdate.Selection;
                        List<ProductDTO> products = new List<ProductDTO>();

                        //section 
                        var section_tarif = selection.Id;
                        var section_child_sub = selection.Children[0].Id;
                        var iB_section_tarif = $"{section_tarif}{section_child_sub}";

                        var IB_products_all = productInventory.products
                            .Where(x => x.productOffering != null);

                        var IB_products = IB_products_all
                            .Where(x => x.productOffering.contractSummaryVisibility);

                        var IB_section = IB_products
                            .Where(x => x.category == "Tariff"
                                        && x.id == iB_section_tarif)
                        .FirstOrDefault();

                        var IB_section_osfKey = IB_section.productOffering.id;

                        selection.OsfKey = IB_section_osfKey.Substring(0, IB_section_osfKey.Length - section_child_sub.Length);
                        selection.Category = IB_section.category;
                        selection.Children[0].OsfKey = IB_section_osfKey.Substring(IB_section_osfKey.Length - section_child_sub.Length, section_child_sub.Length);


                        var query =
                            (
                               from ib in IB_products
                               join s in selection.Children[0].Children on ib.id equals s.Id
                               where ib.id == s.Id
                               select new { s, ib }
                            ).Select(result =>
                              {
                                  result.s.Category = result.ib.category;
                                  result.s.OsfKey = result.ib.productOffering.id;
                                  return result;
                              }).ToList();


                        var newPoducts =
                            from c in IB_products.ToList()
                            join p in query on c.id equals p.ib.id into ps
                            //from p in ps.DefaultIfEmpty()
                            where ps.Count() == 0
                            select new Tree()
                            {
                                Id = c.id,
                                Children = null,
                                OsfKey = c.productOffering.id,
                                Category = c.category,
                                BusinessUnitId = null,
                                IsHardware = false
                            };

                        //var newPoducts = IB_products.ToList()
                        //    .Select(x => new Tree()
                        //    {
                        //        Id = x.id,
                        //        Children = null,
                        //        OsfKey = x.productOffering.id,
                        //        Category = x.category,
                        //        BusinessUnitId = null,
                        //        IsHardware = false
                        //    }).ToList();

                        selection.Children[0].Children.AddRange(newPoducts);
                        selection.Children[0].Children.RemoveAll(x => String.IsNullOrEmpty(x.OsfKey));

                        processedEndPoint = 2;
                        // return products;
                    }
                }
            }
            catch (Exception ex)
            {
                this.logger.LogError($"Cannot load basket: {ex}");
                throw new EasyException(ErrorCodes.Container.Osf.OsfLoadBasket, ex);
            }

            // return null;
        }

       
        async Task<ProductInventory> LoadCustomerFromCustomerSearchAndInstallBase(CustomerDTO customer)
        {
            try
            {
                Random rnd = new Random();
                ProductInventory inventory = new ProductInventory();
                CustomerRequestModel modelCS = new CustomerRequestModel()
                {
                    phoneNumber = customer.Contracts[0].Msisdn, //API is ok even if the number might be witha  separated area code e.g. 0171  12345
                    givenName = customer.Firstname,
                    familyName = customer.Surname,
                    city = customer.Address.City,
                    postalCode = customer.Address.Zip,
                    birthDate = customer.Birthday?.ToString("yyyy-MM-dd"),
                    correlationId = rnd.Next(1001, 2000).ToString() + "1234" + rnd.Next(10, 1000).ToString(), //api does not accept guid, keep this for now - not perfect
                    originator = "easyportal",
                };

                InstalledBaseRequestModel modelIB = new InstalledBaseRequestModel()
                {
                    correlationId = rnd.Next(1001, 2000).ToString() + "1234" + rnd.Next(10, 1000).ToString(), //api does not accept guid, keep this for now - not perfect
                    originator = "easyportal",
                };

                var processedEndPoint = 0;

                var endPoint = "/search";
                var resp = await this.httpHelperService.MakeRequest<CustomerResponseModel>(modelCS, settings.CustomerSearch, endPoint);
                if (resp.Ok)
                {
                    CustomerResponseModel respModel = JsonConvert.DeserializeObject<CustomerResponseModel>(resp.Data.ToString());

                    //the possibilities are the customer might have a VF contract and  a kabel contract , find the vf one, also isnide the account[] we might have double info about 2 vf contracts
                    // the good things is customerid is always the same in this two vf contracts
                    Domain.CustomerSearchModels.Customer customerFromCustomerSearch = respModel.customers.FirstOrDefault(x => x.account.ToList()[0].name == "Mobile");

                    if (customerFromCustomerSearch != null && customerFromCustomerSearch.contactMedium != null)
                    {
                        var addressFromCustomerSearch = customerFromCustomerSearch.contactMedium.FirstOrDefault(x => x.mediumType == "Address");

                        if (addressFromCustomerSearch != null)
                        {
                            customer.Address.Id = addressFromCustomerSearch.characteristic.ToList().Select(x => x.id).First();
                            customer.CustomerId = customerFromCustomerSearch.id;
                            processedEndPoint = 1;
                        }
                    }
                }

                if (processedEndPoint == 1)
                {
                    endPoint = "/installedbase";
                    modelIB.osfCustomerId = customer.CustomerId;
                    var respIB = await this.httpHelperService.MakeRequest<Stream>(modelIB, settings.InstalledBase, endPoint);
                    if (respIB.Ok)
                    {
                        StreamReader reader = new StreamReader(respIB.Data as Stream);
                        string json = reader.ReadToEnd();
                        var respModel = JsonConvert.DeserializeObject<InstalledBaseResponseModel>(json);

                        var productInventory = respModel.productInventory.ToList().FirstOrDefault(x => x.productLineCategory == OSFBookedContractCategory.MobilePostpaid);
                        customer.PartyId = productInventory.partyId;
                        customer.ProductInventoryIdFromInstallBase = productInventory.id;
                        inventory = productInventory;
                        return inventory;
                    }
                }
                return inventory;
            }
            catch (Exception e)
            {
                this.logger.LogError($"Cannot load customer from installbase: {e}");
                throw new EasyException(ErrorCodes.Container.Osf.OsfInstallbaseCustomerSearchProblem, e);
            }
        }

        async Task<List<IEnumerable<ProductDTO>>> LoadGigakombiEligibility(CustomerDTO customer, List<IEnumerable<ProductDTO>> contracts)
        {
            try
            {
                var endPoint = "/bundle/eligibility";

                var headerModel = new BundleRequestModel
                {
                    correlationId = "123456789", //new Guid().ToString(),
                    originator = "easyportal",
                };

                var bodyModel = new BundleEligibilityRequestModel();
                bodyModel.offerContainer = new List<OfferContainerRequest>();
                var containers = new List<OfferContainerRequest>(); 

                contracts.ForEach(x =>
                {
                    if (x.ToList()[0].BrandKey == BrandKeys.Vodafone && x.ToList()[0].ActivationType == EActivationType.updateContract)
                    {
                        List<ProductDTO> basketExistingContract = x.ToList();
                        ProductDTO product = basketExistingContract[0]; // for now it always will be one product existing

                        OfferContainerRequest container = new OfferContainerRequest();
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
                    else if (x.ToList()[0].BrandKey == BrandKeys.Dsl && x.ToList()[0].ActivationType == EActivationType.actDefault)
                    {
                        List<ProductDTO> basketExistingContract = x.ToList();
                        ProductDTO product = basketExistingContract[0]; // for now dsl does not offer multiple product select

                        OfferContainerRequest container = new OfferContainerRequest();
                        container.productLineCategory = OSFBookedContractCategory.DSL;
                        container.processContext = OSFGigakombiEligibilityContextType.NewContract;
                        container.partyId = null;
                        container.tariff = product.OsfKey;
                        container.tariffs = null;
                        container.serviceAddress = new BundleEligibilityAddress()
                        {
                            city = customer.Address.City,
                            postCode = customer.Address.Zip,
                            streetName = customer.Address.Street,
                            streetNr = customer.Address.Nr,
                            locality = "Munchen", //????????
                            addressId = customer.Address.Id
                          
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
                    else if (x.ToList()[0].BrandKey == BrandKeys.Cable && x.ToList()[0].ActivationType == EActivationType.actDefault)
                    { //for now in this case where we do crosseling  kabel multibasekt case will not be possible cuz we will limit the GK UI
                      // maybe in the future kabel multibcase should have the kip product as a third separated element

                        
                    }
                    else if (x.ToList()[0].BrandKey == BrandKeys.Vodafone && x.ToList()[0].ActivationType == EActivationType.actDefault)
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

                    var oCtariffs = respModel.offerContainer.Select(x => x.tariff);
                }

                return contracts;

            }

            catch (Exception e)
            {
                this.logger.LogError($"GigakombiEligibility issue: {e}");
                throw new EasyException(ErrorCodes.Container.Osf.OsfGigakombiEligibilityProblem, e);
            }
        }

        public ProcessDTO MapInfoForTheBookedContract(ProductInventory productInventory, ProcessDTO processDTO)
        {
            if (productInventory.products.Count > 0)
            {
                var product = productInventory.products.FirstOrDefault(x => x.category == OSFProductInventoryCategory.Tariff);
                var hardware = productInventory.products.FirstOrDefault(x => x.category == OSFProductInventoryCategory.Hardware);
                var services = productInventory.products.Where(x => (x.category == OSFProductInventoryCategory.Option || x.category == OSFProductInventoryCategory.Discount)
                && x.productOffering != null && x.productOffering.contractSummaryVisibility).ToList();

                var indexBookedContract = processDTO.Orders.FindIndex(x => x.ActivationType == EActivationType.updateContract);

                var bookedContract = processDTO.Orders[indexBookedContract];

                if (bookedContract == null)
                {
                    throw new EasyException(ErrorCodes.Container.Osf.OsfInstallbaseCustomerSearchProblem, "Bad mapping from easy3, the bookedContract is not found");
                }

                Tree selection = bookedContract.Selection;
                                                              
                selection.OsfKey = product.productOffering.id;
                //in VF booked contract installbase does not return the hardware as a  separated element
                selection.Children[0].Id = bookedContract.Selection.Children[0].Id;
                selection.Children[0].Children = new List<Tree>();

                if (bookedContract.ServicesRemoveList != null)
                {
                    if (bookedContract.ServicesRemoveList.Count > 0 && bookedContract.ServicesRemoveList[0] == "")
                    {
                        bookedContract.ServicesRemoveList = new List<string>();
                    }
                }

                services.ForEach(ser =>
                {
                    Tree treeElement = new Tree(ser.id);
                    treeElement.OsfKey = ser.productOffering.id;
                    treeElement.Category = ser.category;

                    if (bookedContract.ServicesRemoveList!=null)
                    {
                        if (bookedContract.ServicesRemoveList.Count > 0)
                        {
                            if (!bookedContract.ServicesRemoveList.Any(s => ser.id.Contains(s))) // if true dont add, the user wants one of his booked services removed
                            {
                                selection.Children[0].Children.Add(treeElement);
                            }
                        }
                        else
                        {
                            selection.Children[0].Children.Add(treeElement);
                        }
                    }
                    else
                    {
                        selection.Children[0].Children.Add(treeElement);
                    }             
                });

                bookedContract.Selection = selection;

                processDTO.Orders[indexBookedContract] = bookedContract;

                return processDTO;
            }
            else
            {
                throw new EasyException(ErrorCodes.Container.Osf.OsfInstallbaseCustomerSearchProblem, "No products info from installbase");
            }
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

        async Task Process(IOsfContainer container, OrderDTO order, EEasy3LogicalBusinessCasesForCS csEXistingCustomerLogicalType)
        {

            
            var index = -1;

            foreach (var product in this.basket)
            {
                index++;

                var csOrder = container.GetOrder();

                var csProduct = this.InitializeProduct(container);

                var productVfOSFkey = "";

                if (container.GetContainerType() == EOsfContainerType.Mobile && (order.ActivationType == Easy.Domain.Common.Enums.EActivationType.updateContract && (csEXistingCustomerLogicalType == EEasy3LogicalBusinessCasesForCS.contractExtensionWithCurrentTariff || csEXistingCustomerLogicalType == EEasy3LogicalBusinessCasesForCS.crosseling)))
                {
                    productVfOSFkey = product.OsfKey;
                }

                if (container.GetContainerType() == EOsfContainerType.Mobile)
                {
                    await csProduct.ApplyPcat(index,csOrder, container.GetContainerType() == EOsfContainerType.Mobile && (order.ActivationType == Easy.Domain.Common.Enums.EActivationType.updateContract && (csEXistingCustomerLogicalType == EEasy3LogicalBusinessCasesForCS.contractExtensionWithCurrentTariff || csEXistingCustomerLogicalType == EEasy3LogicalBusinessCasesForCS.crosseling ))? productVfOSFkey : (product.OsfKey + product.Hardware[0].OsfKey), this.pcatService, 0, order, false, container);
                }
                else
                {                                
                    await csProduct.ApplyPcat(index,csOrder, product.OsfKey, this.pcatService, 0, order, false, container);
                }

                var csHardware = this.InitializeHardware(container);
                if(container.GetContainerType() != EOsfContainerType.Mobile)
                {
                    await csHardware.ApplyPcat(index, csOrder, product.Hardware[0].OsfKey, this.pcatService, csProduct.MinimumRuntime.Runtime, null, false, null);
                }
               
                if (product.Options != null)
                {

                    foreach (var option in product.Options)
                    {
                        var csOption = this.InitializeOption(container);

                        await csOption.ApplyPcat(index,csOrder, option.OsfKey, this.pcatService, csProduct.MinimumRuntime.Runtime, order, true, container);
                        if (csOption.Key != null) // for now  add only what is inside the pcat
                        {
                            if (this.ApplyMap(csOrder, product.OsfKey, option.OsfKey, csOption))
                            {
                                csProduct.AddOption(csOption);
                            }
                        }                     
                    }
                }
                csOrder.AddProduct(csProduct);

                if (container.GetContainerType() != EOsfContainerType.Mobile) //v.g. open later for vf only in VVL case as an example
                {
                    csOrder.AddHardware(csHardware);
                }

                foreach (var m in this.containerCache.Maps)
                {
                    if (m.ContractSummaryType == Easy.Domain.Data.EOsfContractSummaryType.SetPrice)
                    {
                        this.ApplyPrice(csOrder, csProduct.Key, m);
                    }
                    else if (m.ContractSummaryType == Easy.Domain.Data.EOsfContractSummaryType.Bandwidth) // this does not apply to VF mobile  where this element is part of the product call
                    {
                        this.ApplyBandwidth(csOrder, csProduct.Key, m);
                    }
                    else if (m.ContractSummaryType == Easy.Domain.Data.EOsfContractSummaryType.Fee)
                    {
                        this.ApplyFee(csOrder, csProduct.Key, m);
                    }
                    else if (m.ContractSummaryType == Easy.Domain.Data.EOsfContractSummaryType.Discount)
                    {
                        this.ApplyDiscount(csOrder, csProduct.Key, m);
                    }
                }

                this.Calculate(csOrder);
                //CHECK IF THIS WILL AFFECT VF MOBILE!!!!!!!!!!!
                //  if (csOrder.Totals.SlidingPrice == null) //ask stefanm for better way
                //{
                // this.ApplySlidingPrices(csOrder.Totals, csOrder.Prices);
                //}

                
            }
            XmlSerializer xmlserializer = new XmlSerializer(container.GetType()); //keep for testing

            StringBuilder sb = new StringBuilder();
            using XmlWriter writer = XmlWriter.Create(sb);
            xmlserializer.Serialize(writer, container);
            writer.Close();

            string test = sb.ToString();
        }



        private void Calculate(IOsfOrder order, object entry = null)
        {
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

        private void CalculateObject(IOsfOrder order, IOsfWithPrice price)
        {
            this.ApplySlidingPrices(price.PriceInfo, price.Prices);

            this.ApplyTotals(order, price.PriceInfo, price.Prices);
        }

        private void ApplyTotals(IOsfOrder target, PriceInfoType source, PriceArray items)
        {
            if (source != null)
            {
                target.Totals.OneTimeTotalIncTax += source.OneTimeTotalIncTax;

                if (target.Totals.SlidingPrice == null)
                {
                    target.Totals.SlidingPrice = new SlidingPriceType[source.SlidingPrice.Length];

                    for (int i = 0; i < source.SlidingPrice.Length; i++)
                    {
                        //only for the product/tariff area executed once
                        target.Totals.SlidingPrice[i] = new SlidingPriceType()
                        {
                            StartingMonth = source.SlidingPrice[i].StartingMonth,
                            EndMonth = (source.SlidingPrice[i].EndMonth != null || source.SlidingPrice[i].EndMonth != "0") ? source.SlidingPrice[i].EndMonth : null,
                            MonthlyPriceIncTax = source.SlidingPrice[i].MonthlyPriceIncTax
                        };
                    }
                }
                else
                { //executed after the tariff base is created
                    if (source.SlidingPrice != null)
                    {
                        for (int i = 0; i < target.Totals.SlidingPrice.Length; i++)
                        {
                            //v.g. for now always take the first element since the tariff base price is already created and we need to add the additional perks
                            // like services ,fees, hardware etc
                            //things will change when the service might also has a sliding price then the calc will change
                            target.Totals.SlidingPrice[i].MonthlyPriceIncTax += source.SlidingPrice[0].MonthlyPriceIncTax;
                        }
                    }
                }
            }
            else
            {
                if (items != null)
                {
                    for (int i = 0; i < items.Values.Length; i++)
                    {
                        target.Prices.Values[i] += items.Values[i];
                    }
                }
            }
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
            {
                return;
            }

            var source = this.pcatService.GetProductAsync(map.SourceId).Result;


            for (int i = 0; i < source.DiscountPeriodAmount; i++)
            {
                target.Prices.Values[i] += source.Maf;
            }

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
            }
        }

        private void ApplyDiscount(IOsfOrder order,
        string productKey,
        OsfPropertyMap map)
        {
            var target = order.Find(productKey, map.TargetId);

            if (target != null)
            {
                var source = this.pcatService.GetProductAsync(map.SourceId).Result;

                for (int i = 0; i < source.DiscountPeriodAmount; i++)
                {
                    target.Prices.Values[i] = target.Prices.Values[i] + source.Maf;
                }


                //v.g. very very wrong but keep it as a reffernce that a discount as a xml tag is possible
                // if we give this xml tag it will be visible in the pdf but it will not work in the sliding price precalc correctly, it will just substract itself from the monthy payment
                //without caring for the whole contract duration period
                //if (source.DiscountPeriodAmount > 0)
                //{
                //    PriceInfoType priceInfo = new PriceInfoType();
                //    priceInfo.AddSliding(1, source.DiscountPeriodAmount, source.Maf);
                //    priceInfo.OneTimeTotalIncTax = 0;


                //    order.AddDiscount(new OsfDiscount
                //    {
                //        Name = source.Name,
                //        PriceInfo = priceInfo
                //    });
                //}

            }
        }
    }

    public static class ContractSummaryExtensions
    {
        public static async Task ApplyPcat(          
            this object item,
            int index,
            IOsfOrder order,
            string osfKey,
            IPCatService pcatService,
            int runtime = 0, OrderDTO orderDTO = null, bool isService = false, IOsfContainer container = null)
        {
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
                    i.Feature = pcat.SummaryText != null ? pcat.SummaryText.Split(',').ToList().Select(x => x.Trim()).ToArray() : null;
                }

                if (item is IOsfHardware)
                {
                    var i = item as IOsfHardware;

                    i.PriceInfo = new PriceInfoType()
                    {
                        OneTimeTotalIncTax = pcat.Price
                    };

                    i.Prices = new PriceArray(runtime, pcat.Maf);
                }

                if (item is IOsfProduct && !isService)
                {
                    var i = item as IOsfProduct;

                    i.MinimumRuntime = new RuntimeType(pcat.MinimumContractDuration == 0 ? (int)pcat.InitialPeriod : pcat.MinimumContractDuration); //v.g.  since in this case minimum_contract_duration is 0 and we rely on minimumruntime for price calc-> switch to initialperiod
                    i.CancellationPeriod = new RuntimeType(pcat.CancellationPeriod);

                    i.PriceInfo = new PriceInfoType()
                    {
                        OneTimeTotalIncTax = pcat.Price
                    };

                    i.Prices = new PriceArray(i.MinimumRuntime.Runtime, pcat.Maf);

                    if (orderDTO != null && container.GetContainerType() == EOsfContainerType.Mobile)
                    {
                        //if(orderDTO.ActivationType == Easy.Domain.Common.Enums.EActivationType.updateContract)
                        //{
                        //    i.TechType = orderDTO.Selection.Id + orderDTO.Selection.Children[0].Id;
                        //}
                        //else
                        //{
                        //    i.TechType = orderDTO.Selection.Children[0].Id + orderDTO.Selection.Children[0].Children[0].Id;
                        //}
                        i.TechType = osfKey;
                   
                        i.AutomaticProlongation = new RuntimeType((int)pcat.AdditionalPeriod);
                    }
                    else
                    {
                        i.TechType = orderDTO.Selection.Children[index].Id;
                    }

                    if (container.GetContainerType() == EOsfContainerType.Mobile)
                    {
                        OsfBandWidth bandwidth = new OsfBandWidth();
                        bandwidth.UpMax = pcat.BandwidthUpMax;
                        bandwidth.DownMax = pcat.BandwidthDownMax;
                        i.SetBandwidth(bandwidth);
                    }
                }

                if (item is IOsfOption && isService)
                {
                    var i = item as IOsfOption;
                    if (orderDTO != null && container.GetContainerType() == EOsfContainerType.Mobile)
                    {
                        //if (orderDTO.ActivationType == Easy.Domain.Common.Enums.EActivationType.updateContract)
                        //{
                        //    i.TechType = "";
                        //}

                        i.TechType = osfKey;

                        //i.TechType = orderDTO.Selection.Children[0].Children[0].Children[0].Id;
                        i.Feature = pcat.DisplayNameInventory != null ? pcat.DisplayNameInventory.Split(',').ToList().Select(x => x.Trim()).ToArray() : null;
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
                }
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
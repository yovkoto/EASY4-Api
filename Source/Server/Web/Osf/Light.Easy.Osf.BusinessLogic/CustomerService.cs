namespace Light.Easy.Osf.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;
    using Light.Easy.Cache.BusinessLogic;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Infrastructure;
    using Light.Easy.Domain.Messaging;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Light.Easy.Osf.Domain.CUS;
    using Light.Easy.Osf.Domain.Customer;
    using Light.Easy.Osf.Domain.CustomerSearchModels;
    using Light.Easy.Osf.Domain.getNBAModels;
    using Light.Easy.Osf.Domain.GetNBAModels;
    using Light.Easy.Osf.Domain.InstalledBaseModels;
    using Light.Easy.Osf.Domain.Settings;
    using Light.Easy.Osf.Domain.VVL;
    using Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse;
    using LigReference;
    using MassTransit.Initializers;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using MongoDB.Driver;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Serialization;
    using System.Globalization;
    using static Light.Easy.Domain.Common.Constants;
    using Light.Easy.Osf.Domain.Lead.Request.App;
    using System.Drawing.Drawing2D;
    using Light.Easy.Osf.Domain.Lead.Response;

    public class OsfCustomerService : IOsfCustomerService
    {
        private const string TV = "TV";

        private readonly OsfSettings settings;
        private readonly IDealerCache dealerCache;
        private readonly ILogger<OsfCustomerService> logger;
        private readonly IHttpHelperService httpHelperService;
        private readonly IMongoService mongoService;
        private readonly IVVLService vvLService;
        private readonly ITippService tippService;
        private readonly IConfiguration config;
        private readonly ICache cache;
        private readonly ContainerCache containerCache;
        private readonly ILeadService leadService;

        public OsfCustomerService(
            ILogger<OsfCustomerService> logger,
            IHttpHelperService httpHelperService,
            IOptionsMonitor<OsfSettings> settings, IDealerCache dealerCache,
            IMongoService mongoService,
            IVVLService vvLService,
            ITippService tippService,
            IConfiguration config,
            ICache cache,
            ILeadService leadService)
        {
            this.httpHelperService = httpHelperService;
            this.logger = logger;
            this.settings = settings.CurrentValue ?? throw new ArgumentNullException(nameof(settings));
            this.dealerCache = dealerCache;
            this.mongoService = mongoService;
            this.vvLService = vvLService;
            this.config = config;
            this.tippService = tippService;
            this.cache = cache;
            this.leadService = leadService;
            this.containerCache = new ContainerCache(this.cache);
        }

        /// <summary>
        /// Will prepare existing customer for further processing.
        /// </summary>
        /// <param name="brand">The brand if known.</param>
        /// <param name="context">Operation context <see cref="OperationContext"/>.</param>
        /// <param name="needNba">If true (default) an additional nba request will be executed towards osf.</param>
        /// <returns><see cref="CustomerResultModel"/>.</returns>
        /// <exception cref="EasyException"><see cref="EasyException"/> if customer not found.</exception>
        public async Task<CustomerResultModel> Load(
            string brand,
            OperationContext context,
            bool needNba = true)
        {
            var customer = context.Model as CustomerDTO;

            CustomerResultModel res = await this.LoadCustomer(brand, customer);


            if (brand == BrandKeys.Vodafone)
            {
                await this.LoadLead(res, customer);
            }


            // v.g. 20240214 despite the rules for skipping we have based on https://lightds.atlassian.net/browse/LDEV-307
            // we will skip CS and INSTL in VVL if they are broken and still generate a CS despite the fact we will have errors
            if (string.IsNullOrEmpty(res.CustomerId))
            {
                return res;
            }

            if (customer.SkipInstalledBase)
            {
                return res;
            }

            // 2022-12-01 sm - canntoskip OR canskipp but loadcustomer has returned success
            if (!this.settings.CanSkipOsf || (this.settings.CanSkipOsf && !string.IsNullOrEmpty(res.CustomerId)))
            {
                if (string.IsNullOrEmpty(res.CustomerId))
                {
                    throw new EasyException(ErrorCodes.Container.Osf.OsfCustomerSearchNotFound);
                }

                await this.LoadProducts(brand, res);

                if (needNba && brand == BrandKeys.Vodafone)
                {
                    await this.LoadNBA(brand, res, context.Principal.VoId, context.Principal);
                }
            }

            return res;
        }

        private async Task<CustomerResultModel> LoadLead(CustomerResultModel model, CustomerDTO customerDTO)
        {
            SearchLeadAppRequest searchLeadAppRequest = new SearchLeadAppRequest();
            //"+00491738520029";
            //MsisdnHelper.ToGermanMobile(customerDTO.Contracts[0].Msisdn);
            searchLeadAppRequest.Q = "+00" + customerDTO.Contracts[0].Msisdn;
            searchLeadAppRequest.Fields = new List<string>()
            {
                "Status",
                "Salutation",
                "FirstName",
                "LastName",
              "Phone",
             "Email",
        "Birthdate__c",
        "Address_Id__c",
        "Street_Name__c",
        "House_Number__c",
        "Address_Addition__c",
        "PostalCode",
        "City",
        "Calls__c",
        "Latest_Call__c",
        "Follow_Up__c",
        "Next_Action__c",
        "Provider__c",
        "Current_Sales_Unit_Id__c",
        "Customer_Id__c",
        "Discard_Reason__c",
        "Lead_Id__c",
        "LeadSource",
        "Monthly_Rate__c",
        "Product_Interest__c",
        "Provision_End__c",
        "Sales_Action__c",
        "Sales_Channel__c",
        "External_Id__c",
        "Request_Id__c",
        "CreatedDate",
        "LastModifiedDate"
            };
            searchLeadAppRequest.Statuses = new List<string>() { "New",
        "Working",
        "Follow Up",
        "Waiting" };

            searchLeadAppRequest.Limit = 20;
            searchLeadAppRequest.LeadSearchFieldType = 0;

            try
            {
                var res = await this.leadService.SearchLead(searchLeadAppRequest);

                //                string jsonString = @"{
                //    ""searchRecords"": [
                //        {
                //            ""attributes"": {
                //                ""type"": ""Lead"",
                //                ""url"": ""/services/data/v54.0/sobjects/Lead/00QKL000001S5GF2A0""
                //            },
                //            ""id"": ""00QKL000001S5GF2A0"",
                //            ""status"": ""Waiting"",
                //            ""salutation"": ""Herr"",
                //            ""firstName"": ""Ethan"",
                //            ""lastName"": ""Last_lg366r"",
                //            ""phone"": ""00491738520029"",
                //            ""email"": ""mokk@e.d"",
                //            ""Address_Id__c"": ""1259435"",
                //            ""Street_Name__c"": ""Gottfried-Benn-Str."",
                //            ""House_Number__c"": 15,
                //            ""postalCode"": ""81927"",
                //            ""city"": ""München"",
                //            ""Follow_Up__c"": ""2024-12-12T12:00:00.000+0000"",
                //            ""Next_Action__c"": ""Call back"",
                //            ""Provider__c"": ""LEER126"",
                //            ""Current_Sales_Unit_Id__c"": ""5DY00031"",
                //            ""Lead_Id__c"": ""LMS-0008767"",
                //            ""leadSource"": ""OSF"",
                //            ""Monthly_Rate__c"": 45.78,
                //            ""Product_Interest__c"": ""Fibre"",
                //            ""Provision_End__c"": ""2024-12-10T00:00:00"",
                //            ""Sales_Channel__c"": ""Retail"",
                //            ""External_Id__c"": ""mp72pdrq3ii1i3n6dsrsodbl55"",
                //            ""Request_Id__c"": ""session1"",
                //            ""createdDate"": ""2024-08-22T15:34:44+03:00"",
                //            ""lastModifiedDate"": ""2024-08-22T16:10:12+03:00"",
                //            ""Description"": ""LMS_273_uc4_2""
                //        }
                //    ]
                //}";
                //model.LeadsInfo = JsonConvert.DeserializeObject<SearchLeadResponse>(jsonString);

                model.LeadsInfo = res;
            }
            catch (Exception)
            {
                // just log it dont throw anything
                
            }
            
            return model;
        }

        public async Task<CUSResponse> LoadCUS(CUSData data)
        {
            if (DateTime.TryParse(data.BirthDate, out DateTime parsedDate))
            {
                string normalizedDate = parsedDate.ToString("yyyy-MM-dd");
                data.BirthDate = normalizedDate;
            }

            logger.LogInformation($"Trying to log customer {JsonConvert.SerializeObject(data)}");

            var resp = await this.httpHelperService.MakeRequest<CUSResponse>(data, this.settings.CUSAnonymized, null);

            if (resp.Ok)
            {
                var dataCus = JsonConvert.DeserializeObject<CUSResponse>(resp.Data.ToString()
                                                                         ?? throw new EasyException(ValidationMessages.CUSNotFound));
                var cable = dataCus.Response.Contracts.Cable;
                dataCus.Response.Contracts.TV = new List<Cable>();

                foreach (var cableItem in cable)
                {
                    if (cableItem.ProductInventory == null)
                    {
                        continue;
                    }

                    var tvProductInventories = cableItem.ProductInventory.Where(x => x.Id.StartsWith(TV)).ToList();
                    var cableProductInventories = cableItem.ProductInventory.Where(x => !x.Id.StartsWith(TV)).ToList();

                    cableItem.ProductInventory = cableProductInventories;

                    //make a deep copy so we don't modify the cable product inventory
                    var cableCopy = JsonConvert.DeserializeObject<Cable>(JsonConvert.SerializeObject(cableItem));
                    cableCopy.ProductInventory = tvProductInventories;
                    dataCus.Response.Contracts.TV.Add(cableCopy);
                }

                return dataCus;
            }

            this.logger.LogError(resp.Error.Detail.Text);
            var error = JsonConvert.DeserializeObject<CUSError>(resp.Error.Detail.Text);
            if (error.StatusCode == (int)HttpStatusCode.Accepted)
            {
                error.StatusCode = (int)HttpStatusCode.BadRequest;
                error.Message = ValidationMessages.CUSNotFound;
            }

            throw new EasyException(ErrorCodes.Customer.CustomerNotFoundCUS, error.Message);
        }

        private async Task<CustomerResultModel> LoadCustomer(
            string brand,
            CustomerDTO model)
        {
            CustomerResultModel result = new CustomerResultModel()
            {
                Msisdn = MsisdnHelper.ToGermanMobile(model.Contracts[0].Msisdn),
                BrandId = brand
            };

            var resp = await this.LoadCustomerAuto(brand, model);

            if ((resp == null || resp.Error != null) && this.settings.CanSkipOsf)
                return result;

            if (resp != null && resp.Ok)
            {
                CustomerResponseModel respModel = JsonConvert.DeserializeObject<CustomerResponseModel>(resp.Data.ToString());

                Domain.CustomerSearchModels.Customer customerFromCustomerSearch = new Domain.CustomerSearchModels.Customer();

                if (brand == BrandKeys.Dsl)
                {
                    // v.g. 20220517 information for the future -> https://lightds.atlassian.net/browse/EO-1460
                    // the case was dsl login + crosseling TV
                    // mistake number 1 -> we take the msisdn from the booked contract and use it as a search criteria in cust search, we should take the login fn number
                    // mistake number 2 -> presumambly in this case the response is 5 fn contracts and since we are taking the first fn we use the wrong one for INTSB
                    // we can use the cutsomerid from subhandy(epos) to filter the correct  contract
                    // ultimately we have decided to totally limit parent adding (easy3) in dsl login when we are doing crosseling with tv, for now .....
                    customerFromCustomerSearch = respModel.Customers.FirstOrDefault(x => x.Account.ToList()[0].Type == EAccountType.Fixed);
                }
                else if (brand == BrandKeys.Cable || brand == BrandKeys.Unity)
                {
                    customerFromCustomerSearch = respModel.Customers.FirstOrDefault(x => x.Account.ToList()[0].Type == EAccountType.Cable);
                }
                else
                {
                    customerFromCustomerSearch = respModel.Customers.FirstOrDefault(x => x.Account.ToList()[0].Type == EAccountType.Mobile);
                }

                if (customerFromCustomerSearch != null)
                {
                    result.CustomerId = customerFromCustomerSearch.Id;

                    if (customerFromCustomerSearch.ContactMedium != null)
                    {
                        var addressFromCustomerSearch = customerFromCustomerSearch.ContactMedium.FirstOrDefault(x => x.MediumType == "Address");

                        if (addressFromCustomerSearch != null)
                        {
                            result.AddressId = addressFromCustomerSearch.Characteristic.ToList().Select(x => x.Id).First();
                        }
                    }

                    if (brand == BrandKeys.Dsl && customerFromCustomerSearch.EngagedParty != null)
                    {
                        try
                        {
                            // v.g. there is no point of very deep check we might have many fixed accounts and sadly the msisdn that we entered is not inside in FN in mobile it is there
                            // var individual = customerFromCustomerSearch.engagedParty.ToList().FirstOrDefault(x => x.Individual.Id == customerFromCustomerSearch.account.ToList()[0].id);
                            result.Birthday = customerFromCustomerSearch.EngagedParty.ToList()[0].Individual.BirthDate;
                        }
                        catch (Exception)
                        {
                            // dont break CS because of it the upper info is for DSL customer login
                        }
                    }
                }
            }

            return result;
        }

        private async Task<ApiResponse> LoadCustomerAuto(
            string brand,
            CustomerDTO model)
        {
            try
            {
                CustomerResultModel result = new CustomerResultModel()
                {
                    Msisdn = MsisdnHelper.ToGermanMobile(model.Contracts[0].Msisdn),
                    BrandId = brand
                };

                CustomerRequestModel modelCS = new CustomerRequestModel()
                {
                    subscriberNumber = brand == BrandKeys.Vodafone ? result.Msisdn : null,
                    phoneNumber = brand == BrandKeys.Vodafone ? null : result.Msisdn,
                };

                var endPoint = brand == BrandKeys.Vodafone ? "/search/legacy/mobile" : "/search/legacy/fixed";

                this.settings.CustomerSearch.Url = this.settings.CustomerSearch.Url.Replace("{brand}", brand);

                var resp = await this.httpHelperService.MakeRequest<CustomerResponseModel>(modelCS, this.settings.CustomerSearch, endPoint);

                // 2022-08-02 try again over /search
                if (!resp.Ok && brand == BrandKeys.Vodafone)
                {
                    modelCS = new CustomerRequestModel()
                    {
                        phoneNumber = result.Msisdn,
                        subscriberNumber = result.Msisdn,
                        /*
                        givenName = model.Firstname,
                        familyName = model.Surname,
                        postalCode = model.Address.Zip,
                        birthDate = model.Birthday?.ToString("yyyy-MM-dd"),
                        */
                    };

                    endPoint = "/search";

                    resp = await this.httpHelperService.MakeRequest<CustomerResponseModel>(modelCS, this.settings.CustomerSearch, endPoint);
                }
                else if (!resp.Ok && brand == BrandKeys.Dsl)
                {
                    endPoint = "/search";

                    if (model.Birthday.HasValue)
                    {
                        modelCS.birthDate = model.Birthday.Value.ToString(Light.Easy.Domain.Common.Defaults.DefaultDateFormatIso);
                    }

                    resp = await this.httpHelperService.MakeRequest<CustomerResponseModel>(modelCS, this.settings.CustomerSearch, endPoint);
                }

                return resp;
            }
            catch (EasyException e)
            {
                if (e.ErrorCode == ErrorCodes.Container.Osf.OsfAuthorizeProblems && this.settings.CanSkipOsf)
                    return null;

                throw e;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        private async Task<object> LoadNBA(string brand, CustomerResultModel model, string contextDealerVoid, EasyPrincipal principal)
        {
            string endPoint = string.Empty;
            model.TariffTips = new List<GetNbaResponseModelModified>();
            model.TariffTipsCrossSelling = new List<CategoryNBA>();
            Cache.Domain.Dealer currentDealer;

            try
            {
                currentDealer = await this.dealerCache.GetDealerAsync(contextDealerVoid) ?? throw new Exception("dealerCache.GetDealer() issue");
            }
            catch (Exception e)
            {
                this.logger.LogError($"getNBA issue: The dealer is null. {e}");
                return model;
            }

            string channel = (currentDealer.AccountTypeId & (int)EDealerType.Fachhanedler) == (int)EDealerType.Fachhanedler ? "FH_S_EASY" : "FH_O_EASY";

            var modelNBA = new GetNBARequestModel
            {
                Accounts = new NBAAccount[]
                {
                    new NBAAccount
                    {
                        AccountID = model.CustomerId.Substring(3),
                        SI = "MobileBAN",
                    },
                },
                VOID = currentDealer.Id,
                SCClassification = this.settings.SCCassification,
                ContainerName = this.settings.ContainerName,
                Channel = channel,
                Direction = "Inbound"
            };

            var serializerSettings = new JsonSerializerSettings
            {
                ContractResolver = new DefaultContractResolver
                {
                    NamingStrategy = new PreserveCaseNamingStrategy()
                }
            };

            try
            {
                var respNBA = await this.httpHelperService.MakeRequest<GetNBAResponseModel>(modelNBA, this.settings.GetNBA, endPoint, modelNBA, default(Easy.Domain.Common.Enums.ECashType), false, serializerSettings);

                if (respNBA.Ok)
                {
                    var tariffTips = JsonConvert.DeserializeObject<GetNBAResponseModel>(respNBA.Data.ToString());

                    if (tariffTips.RankedResults != null)
                    {
                        foreach (var result in tariffTips.RankedResults)
                        {
                            if (!string.IsNullOrEmpty(result.OriginAccount.SubscriptionID) && MsisdnHelper.ToGermanMsisdn(result.OriginAccount.SubscriptionID) != MsisdnHelper.ToGermanMsisdn(model.Msisdn))
                            {
                                continue;
                            }

                            var vvlData = await this.vvLService.GetVVLData(result.NBAOfferID);

                            var tippData = await this.tippService.GetTippCellcode(result.NBAOfferID);

                            if (tippData != null)
                            {
                                CategoryNBA categoryNBA = new CategoryNBA();
                                categoryNBA.Key = tippData.CatKey;
                                var index = model.TariffTipsCrossSelling.FindIndex(x => x.Key == categoryNBA.Key);

                                var nbaCrossSell = new GetNbaResponseModelModified
                                {
                                    NbaId = tippData.CellCode,
                                    CampCode = tippData.CampCode,
                                    Title = tippData.Beschreibung,
                                    Services = new List<string>(),
                                    BrandKey = tippData.BrandKey,
                                    CatKey = tippData.CatKey,
                                    Category = result.CommissionPoints,
                                    ProductFamilyIdsAndNames = new GetNbaCrossSellProductFamily
                                    {
                                        Ids = tippData.ProductFamilyIds
                                           .Split(';')
                                           .Select(int.Parse)
                                           .ToList(),
                                        Name = tippData.ProductFamilyName
                                    }
                                };

                                if (tippData.SOC != null)
                                {
                                    nbaCrossSell.Services.Add(tippData.SOC);
                                }

                                if (index > -1)
                                {
                                    model.TariffTipsCrossSelling[index].Nbas.Add(nbaCrossSell);
                                }
                                else
                                {
                                    if (categoryNBA.Nbas == null)
                                    {
                                        categoryNBA.Nbas = new List<GetNbaResponseModelModified>();
                                    }

                                    categoryNBA.Nbas.Add(nbaCrossSell);
                                    model.TariffTipsCrossSelling.Add(categoryNBA);
                                }
                            }

                            if (vvlData != null)
                            {
                                // g.p 06-28-2024 -> Do not allow empty subscription ids for vvl data but only for cross selling
                                if (string.IsNullOrEmpty(result.OriginAccount.SubscriptionID))
                                {
                                    continue;
                                }

                                //1. in some cases like the smart portfolio the sub is virtual added by us 
                                var productWithNoHardware = this.containerCache.Products?.FirstOrDefault(x => x.Id == vvlData.TariffOption);
                                var productSub = new VodafoneProductSub();

                                if (productWithNoHardware != null)
                                {
                                    // so far in easy world products with virtual hardwares have only 1 HW configured
                                    var foundHWcombo = this.containerCache.OptionMaps.FirstOrDefault(x => x.ProductKey == vvlData.TariffOption);
                                    if (foundHWcombo != null)
                                    {
                                        productSub.Id = vvlData.TariffOption;
                                        productSub.Sub = foundHWcombo.HardwareKey;
                                    }
                                    else
                                    {
                                        continue;
                                    }
                                }
                                else
                                {
                                    productSub = VodafoneProductSub.Parse(vvlData.TariffOption);
                                    var product = this.containerCache.Products?.FirstOrDefault(x => x.Id == productSub.Id);

                                    if (product == null)
                                    {
                                        continue;
                                    }

                                    var hardware = this.containerCache.Hardware.FirstOrDefault(x => x.OsfKey == productSub.Sub);

                                    if (hardware == null)
                                    {
                                        continue;
                                    }

                                    var phMap = this.containerCache.OptionMaps.FirstOrDefault(x => x.ProductKey == productSub.Id && x.HardwareKey == productSub.Sub);

                                    if (phMap == null)
                                    {
                                        continue;
                                    }
                                }

                                var nba = new GetNbaResponseModelModified
                                {
                                    NbaId = result.NBAOfferID,
                                    Product = productSub.Id,
                                    Sub = productSub.Sub,
                                    Category = result.CommissionPoints,
                                    Services = new List<string>(),
                                    Title = vvlData.TippText,
                                    UiHint = vvlData.TippText,
                                };

                                if (vvlData.RabattSOC != null)
                                {
                                    nba.Services.Add(vvlData.RabattSOC);
                                }
                                else if (vvlData.SOCTwo != null)
                                {
                                    nba.Services.Add(vvlData.SOCTwo);
                                }

                                model.TariffTips.Add(nba);
                                result.Void = currentDealer.Id;
                                result.Msisdn = model.Msisdn;
                            }

                            result.Id = $"{result.Msisdn}-{result.NBAOfferID}";

                            var mongoFilter = Builders<RankedResult>.Filter.Eq("_id", result.Id) &
                                 Builders<RankedResult>.Filter.Eq(nameof(RankedResult.NBAOfferID), result.NBAOfferID) &
                                 Builders<RankedResult>.Filter.Eq(nameof(RankedResult.Msisdn), result.Msisdn) &
                                 Builders<RankedResult>.Filter.Eq(nameof(RankedResult.Void), result.Void);

                            // 2024-05-22 sm: in some cases in bulk-insert mongo will drop an "duplocate key" so try-catch.
                            try
                            {
                                await this.mongoService.AddUpdateAsync(result, mongoFilter);
                            }
                            catch { }
                        }
                    }
                }
                else
                {
                    model.TariffTipsError = new GetNBAResponseModelError
                    {
                        Error = respNBA.Error.Detail.Text,
                        Code = respNBA.Error.Status
                    };
                }

                return model;
            }
            catch (Exception e)
            {
                this.logger.LogError($"getNBA issue: {e}");
                throw e;
            }
        }

        private async Task LoadProducts(string brand, CustomerResultModel model)
        {
            string endPoint = "/installedbase";

            InstalledBaseRequestModel modelIB = new InstalledBaseRequestModel()
            {
                phoneNumber = model.Msisdn,
                osfCustomerId = model.CustomerId
            };
            try
            {
                var respIB = await this.httpHelperService.MakeRequest<Stream>(modelIB, this.settings.InstalledBase, endPoint);

                if (respIB.Ok)
                {
                    StreamReader reader = new StreamReader(respIB.Data as Stream);

                    string json = reader.ReadToEnd();

                    if (!string.IsNullOrEmpty(json))
                    {
                        var respModel = JsonConvert.DeserializeObject<InstalledBaseResponseModel>(json);

                        var productInventory = new ProductInventory();

                        var inventoryFiltered = respModel.productInventory.Where(x => x.id != null).ToList();

                        model.SetInventory(inventoryFiltered);

                        if (brand == BrandKeys.Vodafone &&
                            respModel.customer != null &&
                            respModel.customer.account != null &&
                            respModel.customer.account.Count > 0)
                        {
                            var foundPayment = respModel.customer.account.Where(x => x.id == respModel.customer.id.Split("_")[1] && x.name == "Mobile").FirstOrDefault();
                            if (foundPayment != null)
                            {
                                model.BillingAccountDetails = respModel.customer.account[0].billingAccountDetails;
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        private class CUSError
        {
            public int StatusCode { get; set; }

            public string Message { get; set; }
        }
    }
}

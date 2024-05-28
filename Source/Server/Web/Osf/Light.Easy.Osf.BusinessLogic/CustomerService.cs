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
    using static Light.Easy.Domain.Common.Constants;

    public class OsfCustomerService : IOsfCustomerService
    {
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

        public OsfCustomerService(
            ILogger<OsfCustomerService> logger,
            IHttpHelperService httpHelperService,
            IOptionsMonitor<OsfSettings> settings, IDealerCache dealerCache,
            IMongoService mongoService,
            IVVLService vvLService,
            ITippService tippService,
            IConfiguration config,
            ICache cache)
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
            this.containerCache = new ContainerCache(this.cache);
        }

        public async Task<CustomerResultModel> Load(string brand, OperationContext context)
        {
#if DEBUG
            // string f = "f:\\cs.json";
            // if (File.Exists(f))
            // {
            //    return JsonConvert.DeserializeObject<CustomerResultModel>(File.ReadAllText(f));
            // }

#endif
            var customer = context.Model as CustomerDTO;


            CustomerResultModel res = await this.LoadCustomer(brand, customer);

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
                    throw new EasyException(ErrorCodes.Container.Osf.OsfCustomerSearchNotFound);

                await this.LoadProducts(brand, res);

                if (brand == BrandKeys.Vodafone)
                    await this.LoadNBA(brand, res, context.Principal.VoId, context.Principal);
            }

            return res;
        }

        public async Task<CUSResponse> LoadCUS(CUSData data)
        {
            if (DateTime.TryParse(data.BirthDate, out DateTime parsedDate))
            {
                string normalizedDate = parsedDate.ToString("yyyy-MM-dd");
                data.BirthDate = normalizedDate;
            }

            var resp = await this.httpHelperService.MakeRequest<CUSResponse>(data, this.settings.CUS, null);

            if (resp.Ok)
            {
                var dataUnanonymized = JsonConvert.DeserializeObject<CUSResponse>(resp.Data.ToString());

                var msisdn = dataUnanonymized.Response.Contracts.Mobile.Select(x => x.Msisdn).First();

                if (!string.IsNullOrEmpty(msisdn.ToString()))
                {
                    var respAnonymized = await this.httpHelperService.MakeRequest<CUSResponse>(data, this.settings.CUSAnonymized, null);

                    var dataCUS = JsonConvert.DeserializeObject<CUSResponse>(respAnonymized.Data.ToString());

                    if (dataCUS.Response.Contracts.Mobile != null && dataCUS.Response.Contracts.Mobile.Any())
                    {
                        dataCUS.Response.Contracts.Mobile.First().Msisdn = msisdn.ToString();
                    }

                    return dataCUS;
                }

                return JsonConvert.DeserializeObject<CUSResponse>(resp.Data.ToString());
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
                currentDealer = this.dealerCache.GetDealer(contextDealerVoid) ?? throw new Exception("dealerCache.GetDealer() issue");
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
                //var test = "{\r\n  \"Status\": \"Ok\",\r\n  \"Message\": \"\",\r\n  \"RankedResults\": [\r\n    {\r\n      \"Group\": \"EASY\",\r\n      \"Issue\": \"Treatments\",\r\n      \"InteractionID\": \"5673679967422889552\",\r\n      \"OriginAccount\": {\r\n        \"AccountID\": \"14965557\",\r\n        \"SubscriptionID\": \"GSM1737151176\",\r\n        \"SI\": \"MobileBAN\"\r\n      },\r\n      \"Priority\": 0.0,\r\n      \"Channel\": \"FH_O_EASY\",\r\n      \"Label\": \"Offer\",\r\n      \"CustomerID\": \"46828766\",\r\n      \"Direction\": \"Inbound\",\r\n      \"Name\": \"MCC_4043;FH_NBA_SRMT5221_05_P\",\r\n      \"Type\": \"Offer\",\r\n      \"NBAOfferID\": \"FH_NBA_SRMT5221_05_P\",\r\n      \"CampaignID\": \"P-4\",\r\n      \"Packages\": [\r\n        {\r\n          \"Account\": {\r\n            \"SubscriptionID\": \"GSM1737151176\",\r\n            \"AccountID\": \"14965557\",\r\n            \"SI\": \"MobileSubscr\"\r\n          },\r\n          \"ProcessContext\": \"RETBLU\"\r\n        }\r\n      ],\r\n      \"CommissionPoints\": 4,\r\n      \"CommunicationAvailable\": \"\",\r\n      \"ChannelRemarks\": \"VVL mit Smart Lite\"\r\n    },\r\n    {\r\n      \"Group\": \"EASY\",\r\n      \"Issue\": \"Treatments\",\r\n      \"InteractionID\": \"5673679967422889552\",\r\n      \"OriginAccount\": {\r\n        \"AccountID\": \"14965557\",\r\n        \"SubscriptionID\": \"GSM1737151176\",\r\n        \"SI\": \"MobileBAN\"\r\n      },\r\n      \"Priority\": 0.0,\r\n      \"Channel\": \"FH_O_EASY\",\r\n      \"Label\": \"Offer\",\r\n      \"CustomerID\": \"46828766\",\r\n      \"Direction\": \"Inbound\",\r\n      \"Name\": \"MCC_4043;FH_NBA_SRMT5222_05_P\",\r\n      \"Type\": \"Offer\",\r\n      \"NBAOfferID\": \"FH_NBA_SRMT5222_05_P\",\r\n      \"CampaignID\": \"P-4\",\r\n      \"Packages\": [\r\n        {\r\n          \"Account\": {\r\n            \"AccountID\": \"14965557\",\r\n            \"SubscriptionID\": \"GSM1737151176\",\r\n            \"SI\": \"MobileSubscr\"\r\n          },\r\n          \"ProcessContext\": \"RETBLU\"\r\n        }\r\n      ],\r\n      \"CommissionPoints\": 4,\r\n      \"CommunicationAvailable\": \"\",\r\n      \"ChannelRemarks\": \"VVL mit Smart S\"\r\n    },\r\n    {\r\n      \"Group\": \"EASY\",\r\n      \"Issue\": \"Treatments\",\r\n      \"InteractionID\": \"5673679967422889552\",\r\n      \"OriginAccount\": {\r\n        \"AccountID\": \"14965557\",\r\n        \"SubscriptionID\": \"GSM1737151176\",\r\n        \"SI\": \"MobileBAN\"\r\n      },\r\n      \"Priority\": 0.0,\r\n      \"Channel\": \"FH_O_EASY\",\r\n      \"Label\": \"Offer\",\r\n      \"CustomerID\": \"46828766\",\r\n      \"Direction\": \"Inbound\",\r\n      \"Name\": \"MCC_4043;FH_NBA_SRMT5223_05_P\",\r\n      \"Type\": \"Offer\",\r\n      \"NBAOfferID\": \"FH_NBA_SRMT5223_05_P\",\r\n      \"CampaignID\": \"P-4\",\r\n      \"Packages\": [\r\n        {\r\n          \"Account\": {\r\n            \"AccountID\": \"14965557\",\r\n            \"SubscriptionID\": \"GSM1737151176\",\r\n            \"SI\": \"MobileSubscr\"\r\n          },\r\n          \"ProcessContext\": \"RETBLU\"\r\n        }\r\n      ],\r\n      \"CommissionPoints\": 4,\r\n      \"CommunicationAvailable\": \"\",\r\n      \"ChannelRemarks\": \"VVL mit Smart M\"\r\n    },\r\n    {\r\n      \"Group\": \"EASY\",\r\n      \"Issue\": \"Treatments\",\r\n      \"InteractionID\": \"5673679967422889552\",\r\n      \"OriginAccount\": {\r\n        \"AccountID\": \"14965557\",\r\n        \"SubscriptionID\": \"GSM1737151176\",\r\n        \"SI\": \"MobileBAN\"\r\n      },\r\n      \"Priority\": 0.0,\r\n      \"Channel\": \"FH_O_EASY\",\r\n      \"Label\": \"Offer\",\r\n      \"CustomerID\": \"46828766\",\r\n      \"Direction\": \"Inbound\",\r\n      \"Name\": \"MCC_4043;FH_NBA_SRMT5224_05_P\",\r\n      \"Type\": \"Offer\",\r\n      \"NBAOfferID\": \"FH_NBA_SRMT5224_05_P\",\r\n      \"CampaignID\": \"P-4\",\r\n      \"Packages\": [\r\n        {\r\n          \"Account\": {\r\n            \"AccountID\": \"14965557\",\r\n            \"SubscriptionID\": \"GSM1737151176\",\r\n            \"SI\": \"MobileSubscr\"\r\n          },\r\n          \"ProcessContext\": \"RETBLU\"\r\n        }\r\n      ],\r\n      \"CommissionPoints\": 4,\r\n      \"CommunicationAvailable\": \"\",\r\n      \"ChannelRemarks\": \"VVL mit Smart L\"\r\n    },\r\n    {\r\n      \"Group\": \"EASY\",\r\n      \"Issue\": \"Treatments\",\r\n      \"InteractionID\": \"5673679967422889552\",\r\n      \"OriginAccount\": {\r\n        \"AccountID\": \"14965557\",\r\n        \"SubscriptionID\": \"GSM1737151176\",\r\n        \"SI\": \"MobileBAN\"\r\n      },\r\n      \"Priority\": 0.0,\r\n      \"Channel\": \"FH_O_EASY\",\r\n      \"Label\": \"Offer\",\r\n      \"CustomerID\": \"46828766\",\r\n      \"Direction\": \"Inbound\",\r\n      \"Name\": \"MCC_4043;FH_NBA_SRMT5225_05_P\",\r\n      \"Type\": \"Offer\",\r\n      \"NBAOfferID\": \"FH_NBA_SRMT5225_05_P\",\r\n      \"CampaignID\": \"P-4\",\r\n      \"Packages\": [\r\n        {\r\n          \"Account\": {\r\n            \"SubscriptionID\": \"GSM1737151176\",\r\n            \"AccountID\": \"14965557\",\r\n            \"SI\": \"MobileSubscr\"\r\n          },\r\n          \"ProcessContext\": \"RETBLU\"\r\n        }\r\n      ],\r\n      \"CommissionPoints\": 4,\r\n      \"CommunicationAvailable\": \"\",\r\n      \"ChannelRemarks\": \"VVL mit Smart XL\"\r\n    },\r\n    {\r\n      \"Group\": \"EASY\",\r\n      \"Issue\": \"Treatments\",\r\n      \"InteractionID\": \"5673679967422889552\",\r\n      \"OriginAccount\": {\r\n        \"AccountID\": \"14965557\",\r\n        \"SubscriptionID\": \"GSM1737151176\",\r\n        \"SI\": \"MobileBAN\"\r\n      },\r\n      \"Priority\": 0.0,\r\n      \"Channel\": \"FH_O_EASY\",\r\n      \"Label\": \"Offer\",\r\n      \"CustomerID\": \"46828766\",\r\n      \"Direction\": \"Inbound\",\r\n      \"Name\": \"MCC_4043;FH_NBA_SRMT5226_05_P\",\r\n      \"Type\": \"Offer\",\r\n      \"NBAOfferID\": \"FH_NBA_SRMT5226_05_P\",\r\n      \"CampaignID\": \"P-4\",\r\n      \"Packages\": [\r\n        {\r\n          \"Account\": {\r\n            \"AccountID\": \"14965557\",\r\n            \"SubscriptionID\": \"GSM1737151176\",\r\n            \"SI\": \"MobileSubscr\"\r\n          },\r\n          \"ProcessContext\": \"RETBLU\"\r\n        }\r\n      ],\r\n      \"CommissionPoints\": 4,\r\n      \"CommunicationAvailable\": \"\",\r\n      \"ChannelRemarks\": \"VVL mit Smart XXL\"\r\n    },\r\n    {\r\n      \"Group\": \"EASY\",\r\n      \"Issue\": \"Treatments\",\r\n      \"InteractionID\": \"5673679967422889552\",\r\n      \"OriginAccount\": {\r\n        \"AccountID\": \"14965557\",\r\n        \"SubscriptionID\": \"\",\r\n        \"SI\": \"MobileBAN\"\r\n      },\r\n      \"Priority\": 2.0,\r\n      \"Channel\": \"FH_O_EASY\",\r\n      \"Label\": \"Info\",\r\n      \"CustomerID\": \"46828766\",\r\n      \"Direction\": \"Inbound\",\r\n      \"Name\": \"MCC_0847;FH_NBA_C_RA0000_XX_P\",\r\n      \"Type\": \"Info\",\r\n      \"NBAOfferID\": \"FH_NBA_C_RA0000_XX_P\",\r\n      \"CampaignID\": \"P-4\",\r\n      \"Packages\": [\r\n        {\r\n          \"Account\": {\r\n            \"AccountID\": \"14965557\",\r\n            \"SI\": \"MobileBAN\"\r\n          },\r\n          \"ProcessContext\": \"ACQ\"\r\n        }\r\n      ],\r\n      \"CommissionPoints\": 0,\r\n      \"CommunicationAvailable\": \"\",\r\n      \"ChannelRemarks\": \"Angebot FamilyCard (BNT)\"\r\n    },\r\n    {\r\n      \"Group\": \"EASY\",\r\n      \"Issue\": \"Treatments\",\r\n      \"InteractionID\": \"5673679967422889552\",\r\n      \"OriginAccount\": {\r\n        \"AccountID\": \"14965557\",\r\n        \"SubscriptionID\": \"\",\r\n        \"SI\": \"MobileBAN\"\r\n      },\r\n      \"Priority\": 6.0,\r\n      \"Channel\": \"FH_O_EASY\",\r\n      \"Label\": \"Info\",\r\n      \"CustomerID\": \"46828766\",\r\n      \"Direction\": \"Inbound\",\r\n      \"Name\": \"MCC_3093;FH_NBA_C_PD0000_XX_P\",\r\n      \"Type\": \"Info\",\r\n      \"NBAOfferID\": \"FH_NBA_C_PD0000_XX_P\",\r\n      \"CampaignID\": \"P-4\",\r\n      \"Packages\": [\r\n        {\r\n          \"Account\": {\r\n            \"AccountID\": \"14965557\",\r\n            \"SI\": \"MobileBAN\"\r\n          },\r\n          \"ProcessContext\": \"ACQ\"\r\n        }\r\n      ],\r\n      \"CommissionPoints\": 0,\r\n      \"CommunicationAvailable\": \"\",\r\n      \"ChannelRemarks\": \"Angebot Vodafone Red+ Data (BNT)\"\r\n    },\r\n    {\r\n      \"Group\": \"EASY\",\r\n      \"Issue\": \"Treatments\",\r\n      \"InteractionID\": \"5673679967422889552\",\r\n      \"OriginAccount\": {\r\n        \"AccountID\": \"14965557\",\r\n        \"SubscriptionID\": \"\",\r\n        \"SI\": \"MobileBAN\"\r\n      },\r\n      \"Priority\": 7.0,\r\n      \"Channel\": \"FH_O_EASY\",\r\n      \"Label\": \"Info\",\r\n      \"CustomerID\": \"46828766\",\r\n      \"Direction\": \"Inbound\",\r\n      \"Name\": \"MCC_1784;FH_NBA_C_MC0000_XX_P\",\r\n      \"Type\": \"Info\",\r\n      \"NBAOfferID\": \"FH_NBA_C_MC0000_XX_P\",\r\n      \"CampaignID\": \"P-4\",\r\n      \"Packages\": [\r\n        {\r\n          \"Account\": {\r\n            \"AccountID\": \"14965557\",\r\n            \"SI\": \"MobileBAN\"\r\n          },\r\n          \"ProcessContext\": \"ACQ\"\r\n        }\r\n      ],\r\n      \"CommissionPoints\": 0,\r\n      \"CommunicationAvailable\": \"\",\r\n      \"ChannelRemarks\": \"Angebot DataGo Datenkarte (BNT)\"\r\n    },\r\n    {\r\n      \"Group\": \"EASY\",\r\n      \"Issue\": \"Treatments\",\r\n      \"InteractionID\": \"5673679967422889552\",\r\n      \"OriginAccount\": {\r\n        \"AccountID\": \"14965557\",\r\n        \"SubscriptionID\": \"GSM1737151176\",\r\n        \"SI\": \"MobileBAN\"\r\n      },\r\n      \"Priority\": 11.0,\r\n      \"Channel\": \"FH_O_EASY\",\r\n      \"Label\": \"Offer\",\r\n      \"CustomerID\": \"46828766\",\r\n      \"Direction\": \"Inbound\",\r\n      \"Name\": \"MCC_4043;FH_NBA_SRMT5220_05_P\",\r\n      \"Type\": \"Offer\",\r\n      \"NBAOfferID\": \"FH_NBA_SRMT5220_05_P\",\r\n      \"CampaignID\": \"P-4\",\r\n      \"Packages\": [\r\n        {\r\n          \"Account\": {\r\n            \"SubscriptionID\": \"GSM1737151176\",\r\n            \"AccountID\": \"14965557\",\r\n            \"SI\": \"MobileSubscr\"\r\n          },\r\n          \"ProcessContext\": \"RETBLU\"\r\n        }\r\n      ],\r\n      \"CommissionPoints\": 2,\r\n      \"CommunicationAvailable\": \"\",\r\n      \"ChannelRemarks\": \"VVL mit Smart Entry\"\r\n    }\r\n  ]\r\n}";
                if (respNBA.Ok)
                {
                    var tariffTips = JsonConvert.DeserializeObject<GetNBAResponseModel>(respNBA.Data.ToString());

                    if (tariffTips.RankedResults != null)
                    {
                        foreach (var result in tariffTips.RankedResults)
                        {
                            if (
                                  string.IsNullOrEmpty(result.OriginAccount.SubscriptionID)
                                ||
                                  (!string.IsNullOrEmpty(result.OriginAccount.SubscriptionID) && result.OriginAccount.SubscriptionID != CustomerResultModel.ConvertMSISDNtoOSFformat(model.Msisdn)))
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

                            await this.mongoService.AddUpdateAsync(result, mongoFilter);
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

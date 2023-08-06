namespace Light.Easy.Osf.BusinessLogic
{
    using System;
    using System;
    using System.IO;
    using System.IO;
    using System.Linq;
    using System.Linq;
    using System.Threading.Tasks;
    using System.Threading.Tasks;
    using Light.Easy.Cache.BusinessLogic;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Light.Easy.Osf.Domain.Customer;
    using Light.Easy.Osf.Domain.CustomerSearchModels;
    using Light.Easy.Osf.Domain.getNBAModels;
    using Light.Easy.Osf.Domain.InstalledBaseModels;
    using Light.Easy.Osf.Domain.Settings;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Serialization;
    using static Light.Easy.Domain.Common.Constants;
    using static Light.Easy.Osf.Domain.getNBAModels.GetNBARequestModel;

    public class OsfCustomerService : IOsfCustomerService
    {
        private readonly IHttpHelperService httpHelperService;
        private ILogger<OsfCustomerService> logger;
        private readonly OsfSettings settings;
        private readonly IDealerCache dealerCache;


        public OsfCustomerService(
            ILogger<OsfCustomerService> logger,
            IHttpHelperService httpHelperService,
            IOptionsMonitor<OsfSettings> settings, IDealerCache dealerCache)
        {
            this.httpHelperService = httpHelperService;
            this.logger = logger;
            this.settings = settings.CurrentValue ?? throw new ArgumentNullException(nameof(settings));
            this.dealerCache = dealerCache;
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

            // 2022-12-01 sm - canntoskip OR canskipp but loadcustomer has returned success
            if (!this.settings.CanSkipOsf || (this.settings.CanSkipOsf && !string.IsNullOrEmpty(res.CustomerId)))
            {
                if (string.IsNullOrEmpty(res.CustomerId))
                {
                    throw new EasyException(ErrorCodes.Container.Osf.OsfCustomerSearchNotFound);
                }

                await this.LoadProducts(brand, res);

                if (brand == BrandKeys.Vodafone)
                {
                    await this.LoadNBA(brand, res, context.Principal.VoId);
                }
            }

            return res;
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
            {
                return result;
            }

            if (resp.Ok)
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
                    customerFromCustomerSearch = respModel.customers.FirstOrDefault(x => x.account.ToList()[0].Type == EAccountType.Fixed);
                    result.CustomerId = customerFromCustomerSearch.id;
                }
                else if (brand == BrandKeys.Cable || brand == BrandKeys.Unity)
                {
                    customerFromCustomerSearch = respModel.customers.FirstOrDefault(x => x.account.ToList()[0].Type == EAccountType.Cable);

                    result.CustomerId = customerFromCustomerSearch.id;
                }
                else
                {
                    customerFromCustomerSearch = respModel.customers.FirstOrDefault(x => x.account.ToList()[0].Type == EAccountType.Mobile);

                    result.CustomerId = customerFromCustomerSearch.id;
                }

                if (customerFromCustomerSearch != null && customerFromCustomerSearch.contactMedium != null)
                {
                    var addressFromCustomerSearch = customerFromCustomerSearch.contactMedium.FirstOrDefault(x => x.mediumType == "Address");

                    if (addressFromCustomerSearch != null)
                    {
                        result.AddressId = addressFromCustomerSearch.characteristic.ToList().Select(x => x.id).First();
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

                var endPoint = brand == BrandKeys.Vodafone ? "/search/legacy/mobile" : "/search";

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

                return resp;
            }
            catch (EasyException e)
            {
                if (e.ErrorCode == ErrorCodes.Container.Osf.OsfAuthorizeProblems && this.settings.CanSkipOsf)
                {
                    return null;
                }

                throw e;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        private async Task<object> LoadNBA(string brand, CustomerResultModel model, string contextDealerVoid)
        {
            string endPoint = string.Empty;
            var channel = "OSF";
            Cache.Domain.Dealer currentDealer = null;
            model.TariffTips = new GetNBAResponseModel();

            try
            {
                currentDealer = this.dealerCache.GetDealer(contextDealerVoid) ?? throw new Exception("dealerCache.GetDealer() issue");
            }
            catch (Exception e)
            {
                this.logger.LogError($"getNBA issue: The dealer is null. {e}");
                return model;
            }

            if (ContainerContext.Current.Configuration.Mode == Easy.Domain.Common.Configuration.EMode.prod)
            {
                channel = currentDealer.AccountTypeId == (int)EDealerType.Fachhanedler ? "FH_S_EASY" : "FH_O_EASY";
            }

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
                    model.TariffTips = JsonConvert.DeserializeObject<GetNBAResponseModel>(respNBA.Data.ToString());
                }
                else
                {
                    model.TariffTips.GetNBAResponseModelError.Error = respNBA.Error.Detail.Text;
                    model.TariffTips.GetNBAResponseModelError.Code = respNBA.Error.Status;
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

                        if (brand == BrandKeys.Vodafone && respModel.customer != null && respModel.customer.account != null && respModel.customer.account.Count > 0)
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
    }
}

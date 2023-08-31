using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Light.Easy.EposParser.Web")]

namespace Light.Easy.EposParser.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net.Http;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Xml.Serialization;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Brand;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Dsl.Domain.Dtos.Responses;
    using Light.Easy.Dsl.Domain.Xml;
    using Light.Easy.Epos.Domain.Messaging;
    using Light.Easy.Gateway.Domain.PortalHub;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse;
    using Light.Easy.Web.Vf.Domain.Xml.SyncRetrieveGroupInformation;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    internal class ParserService : Abstractions.IParserService
    {
        private static readonly List<byte[]> MessageBuffer = new List<byte[]>();
        private static DateTime lastProcessedTime = DateTime.MinValue;

        private readonly SemaphoreSlim messageSemaphore = new SemaphoreSlim(1);
        private readonly IBus bus;
        private readonly ICache cache;
        private readonly ILogger<ParserService> logger;

        public ParserService(
            IBus bus,
            ICache cache,
            ILogger<ParserService> logger)
        {
            this.bus = bus;
            this.logger = logger;
            this.cache = cache;
        }

        public async Task Parse(IEposOutputMessage eposOutputMessage)
        {
            this.logger.LogInformation($"Recieved Xml for parsing: FileName: {eposOutputMessage.FileName}, Error: {eposOutputMessage.HasError}, IsPdf: {eposOutputMessage.IsPdf}, OrderId: {eposOutputMessage.OrderId}");

            string orderId = eposOutputMessage.OrderId;

            EEposRequestType requestType = EposContractId.GetEposRequestTypeCase(orderId);

            if (requestType == EEposRequestType.DslLogin)
            {
                await this.ParseDslCustomerLogin(eposOutputMessage);
            }
            else if (requestType == EEposRequestType.VfLogin)
            {
                await this.ParseVfCustomerLogin(eposOutputMessage);
            }
            else if (requestType == EEposRequestType.Undefined)
            {
                throw new EasyException(ErrorCodes.Parser.EEposRequestTypeInvalid);
            }
        }

        private async Task ParseVfCustomerLogin(IEposOutputMessage eposOutputMessage)
        {
            await this.messageSemaphore.WaitAsync(); // Wait for semaphore to be available

            try
            {
                MessageBuffer.Add(await eposOutputMessage.Xml.Value);

                if (MessageBuffer.Count == 2 && (DateTime.UtcNow - lastProcessedTime).TotalMilliseconds > 1000)
                {
                    OperationContextTyped<CustomerDTO> operationContextTyped = await this.cache.GetObjectAsync<OperationContextTyped<CustomerDTO>>("LoginData");
                    operationContextTyped.Unwrap();

                    string xmlsyncRetrieveGroupInformation = Encoding.UTF8.GetString(MessageBuffer[0]);
                    ResponseVfGroupGet syncRetrieveGroupInformationResponse = XmlSerializerExtensions.Deserialize<ResponseVfGroupGet>(xmlsyncRetrieveGroupInformation);

                    string xmlVF = Encoding.UTF8.GetString(MessageBuffer[1]);
                    SubHandyVf vfResponse = XmlSerializerExtensions.Deserialize<SubHandyVf>(xmlVF);

                    ProcessDTO process = this.MapToProcessDTO(syncRetrieveGroupInformationResponse, vfResponse, operationContextTyped);

                    await this.cache.RemoveAsync("LoginData");
                    lastProcessedTime = DateTime.UtcNow;
                    MessageBuffer.Clear();

                    await this.bus.Publish(new PortalOutput()
                    {
                        ProcessDTO = process,
                    });
                }
            }
            catch (Exception ex)
            {
                this.logger.LogDebug($"Error deserializing the {ex.Message}");
                MessageBuffer.Clear();
            }
            finally
            {
                if (MessageBuffer.Count >= 2)
                    MessageBuffer.Clear();

                this.messageSemaphore.Release();
            }
        }

        private async Task ParseDslCustomerLogin(IEposOutputMessage eposOutputMessage)
        {
            var response = new LoginCustomerResponseDto()
            {
                Process = new ProcessDTO(),
                OrderId = eposOutputMessage.OrderId
            };

            try
            {
                using var ms = new MemoryStream(await eposOutputMessage.Xml.Value);
                XmlSerializer xmlSerializer = null;
                if (!eposOutputMessage.HasError)
                {
                    CustomerLoginResponseEn responseObject = null;

                    xmlSerializer = new XmlSerializer(typeof(CustomerLoginResponseEn));
                    responseObject = (CustomerLoginResponseEn)xmlSerializer.Deserialize(ms);

                    if (responseObject.syncFixedNetGetCustomerData[0].responseStatus.customerDataFound != null)
                    {
                        SyncFixedNetGetCustomerData data = responseObject.syncFixedNetGetCustomerData[0];
                        var pc = data.customerInformation.customerInformationData.customerAsIs.mainPrivateCustomer;

                        var prod = data.customerInformation.productOfferingSubscription;

                        if (prod == null)
                        {
                            if (data.responseStatus != null && data.responseStatus.backendHint != null && data.responseStatus.backendHint.hintText != null)
                            {
                                throw new EasyException(ErrorCodes.Parser.DslCustomerLoginFailed, data.responseStatus.backendHint.hintText);
                            }
                            else
                            {
                                throw new EasyException(ErrorCodes.Parser.DslCustomerProductMissing);
                            }
                        }

                        var ser = new List<string>();

                        // v.g. 26.01.2022 with lovely epos u never know if these elements will even exist
                        if (prod != null && prod.voice_ProductOfferingOccurrence != null)
                        {
                            if (prod.voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle != null)
                            {
                                if (prod.voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.chargingOptions_Product != null)
                                {
                                    if (prod.voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.chargingOptions_Product.tariffOptions != null)
                                    {
                                        if (prod.voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.chargingOptions_Product.tariffOptions.Count > 0)
                                        {
                                            ser = prod.voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.chargingOptions_Product.tariffOptions.Select(serv => serv.code).ToList();
                                        }
                                    }
                                }
                            }
                        }

                        /*if (prod?.voice_ProductOfferingOccurrence?.fixedNetVoice_ProductBundle?.chargingOptions_Product?.tariffOptions?.Count > 0)
                        {
                            ser = prod.voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.chargingOptions_Product.tariffOptions.Select(serv => serv.code).ToList();
                        }*/

                        var billing = data.customerInformation.customerInformationData.billingAccount.methodOfPayment;

                        response.Process = new ProcessDTO()
                        {
                            Customer = new CustomerDTO()
                            {
                                Salutation = pc.individual.salutation == "Herr" ? ESalutation.male : ESalutation.female,
                                Firstname = pc.individual.forename,
                                Surname = pc.individual.name,

                                // roleId = pc.individual.roleId,
                                // number = pc.contactMedium.fixedNetPhoneNumber == null ? null
                                // : new MobileNumber()
                                // {
                                //     NDC = pc.contactMedium.fixedNetPhoneNumber.areaCode,
                                //     MSISDN = pc.contactMedium.fixedNetPhoneNumber.localNumber
                                // },
                                Email = pc.contactMedium.emailAddress,
                                Birthday = DateTime.Parse(pc.individual.birthDate),
                                Password = data.customerInformation.customerInformationData.userPassword,
                                Payment = billing != null && billing.paymentMethod.ToLower() != "manual" ? new Domain.Data.DTO.PaymentDTO()
                                {
                                    Iban = billing.bankAccount.IBAN,
                                    Owner = billing.bankAccount.owner
                                }
                                : null,
                                Address = new Domain.Shared.Models.Address()
                                {
                                    Street = pc.address.street,
                                    Nr = pc.address.streetNumber,
                                    City = pc.address.city,
                                    Zip = pc.address.postalCode,
                                    Nre = pc.address.citySuffixName ?? null
                                },
                                Contracts = new List<Domain.Data.DTO.ContractDTO>()
                                    {
                                        new Domain.Data.DTO.ContractDTO()
                                        {
                                            RemoteCustomerId = data.customerInformation.customerNumber,
                                            Msisdn = pc.contactMedium.fixedNetPhoneNumber == null ? string.Empty : pc.contactMedium.fixedNetPhoneNumber.ToString("-"),

                                            // brandKey = BrandKeys.DSL,
                                            ContractStartDate = DateTime.Parse(prod.contractStartDate),

                                            // contractEnd = DateTime.Parse(prod.contractDurationEnd),
                                            // contractFirstActivation = DateTime.Parse(prod.signDate),
                                            BookedProduct = new Domain.Data.DTO.ProductDTO()
                                            {
                                                Id = prod.productOfferingCode,
                                                Name = prod.productOfferingName,

                                                // sub = prod.hardware_ProductOfferingOccurrence != null && prod.hardware_ProductOfferingOccurrence.Count > 0 ? prod.hardware_ProductOfferingOccurrence[0].hw_Product.hwCode : null, //multiple hardwares?
                                                // services = ser,
                                                // serialNumber = prod.serialNumber,
                                                // minimumContractDuration = prod.minimumContractDuration,
                                                // voice_ProductOfferingOccurrence = JsonConvert.SerializeObject(prod.voice_ProductOfferingOccurrence),
                                                // internetFlat_ProductOfferingOccurrence = JsonConvert.SerializeObject(prod.internetFlat_ProductOfferingOccurrence),
                                                // hardware_ProductOfferingOccurrence = JsonConvert.SerializeObject(prod.hardware_ProductOfferingOccurrence),
                                                // security_ProductOfferingOccurrence = prod.security_ProductOfferingOccurrence != null ? JsonConvert.SerializeObject(prod.security_ProductOfferingOccurrence) : "",
                                                // masteredInAO = prod.masteredInAO,
                                                // lineType = data.lineType
                                            },

                                            // contactMediumNumber = pc.contactMedium != null && pc.contactMedium.mobilePhoneNumber != null ? new Web.Models.Order.MobilePhoneNumber()
                                            // {
                                            //     prefix = pc.contactMedium.mobilePhoneNumber.prefix,
                                            //     localNumber = pc.contactMedium.mobilePhoneNumber.localNumber
                                            // } : null,
                                            // contactMediumFestnetzNumber = pc.contactMedium != null && pc.contactMedium.fixedNetPhoneNumber != null ? new Web.Models.Order.FixedNetPhoneNumber()
                                            // {
                                            //     areaCode = pc.contactMedium.fixedNetPhoneNumber.areaCode,
                                            //     localNumber = pc.contactMedium.fixedNetPhoneNumber.localNumber
                                            // } : null,
                                            BookableProducts = new List<Domain.Data.DTO.ProductDTO>(),

                                            // bookableServices = new List<string>(),

                                            // v.g. since products are based on  availability in tw case and based on booked product there is no point in asking the db for all dsl products  here
                                            // here so far we dont have an availability check dsl so do the whole logic in the ui
                                            // c.contract.bookableProducts = data.GetBookableProductsDSL();
                                            // it is hardcoded and not based on rule https://lightds.atlassian.net/browse/EPS-812
                                            Actions = new List<Domain.Data.DTO.CustomerActivityDTO>()
                                            {
                                                new Domain.Data.DTO.CustomerActivityDTO()
                                                {
                                                    Type = Domain.Data.DTO.ECustomerActionType.undefined,
                                                    Name = "Tarifwechsel",
                                                    at = (int)EActivationType.updateContract,
                                                    businessCase = EBusinessCase.tw,
                                                    Active = true,
                                                    PossibleFrom = new DateTime(1900, 1, 1),
                                                    Purchase = Domain.Data.DTO.ECustomerActionPurchase.gelb
                                                }
                                            },

                                            // status = new CustomerStatus()
                                            // {
                                            //     billingAccountStatus = new Web.Models.Order.BillingAccountStatus()
                                            //     {
                                            //         accountNumber = data.customerInformation.customerInformationStatus.billingAccountStatus.accountNumber,
                                            //         dunning = data.customerInformation.customerInformationStatus.billingAccountStatus.dunning,
                                            //         dueDate = data.customerInformation.customerInformationStatus.billingAccountStatus.dueDate
                                            //     },
                                            //     customerType = new Web.Models.Order.CustomerType()
                                            //     {
                                            //         category = data.customerInformation.customerInformationStatus.customerType.category,
                                            //         serviceProvider = data.customerInformation.customerInformationStatus.customerType.serviceProvider
                                            //     }
                                            // }
                                        } // end ContractDTO
                                    },  // end Contracts
                            } // end CustomerDTO
                        };

                        var c = response.Process.Customer;

                        if (ser.Count == 0 || ser.IndexOf("V0987") == -1)
                        {
                            // v.g. hardcoded because of -> https://lightds.atlassian.net/jira/software/projects/EPS/boards/17?selectedIssue=EPS-193
                            c.Contracts[0].BookableOptions.Add(new Domain.Data.DTO.OptionDTO()
                            {
                                Id = "V0987",
                                Type = EServiceType.option
                            });
                        }

                        // v.g. https://lightds.atlassian.net/browse/EO-1567
                        // if (pc.contactMedium.fixedNetPhoneNumber != null)
                        // {
                        //     c.number = new MobileNumber()
                        //     {
                        //         NDC = pc.contactMedium.fixedNetPhoneNumber.areaCode,
                        //         MSISDN = pc.contactMedium.fixedNetPhoneNumber.localNumber
                        //     };
                        // }
                        // if (pc.contactMedium.mobilePhoneNumber != null)
                        // {
                        //     c.number = new MobileNumber()
                        //     {
                        //         NDC = pc.contactMedium.mobilePhoneNumber.prefix,
                        //         MSISDN = pc.contactMedium.mobilePhoneNumber.localNumber
                        //     };
                        // }

                        // if (
                        // prod.voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle != null
                        // && prod.voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.fixedNetVoiceAccess_Product != null
                        // && prod.voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.fixedNetVoiceAccess_Product.accessNumber != null
                        // && prod.voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.fixedNetVoiceAccess_Product.accessNumber.Count > 0) //better safe than sorry...
                        // {
                        //     c.contract.contactMediumFestnetzNumber = new Web.Models.Order.FixedNetPhoneNumber()
                        //     {
                        //         areaCode = prod.voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.fixedNetVoiceAccess_Product.accessNumber[0].areaCode,
                        //         localNumber = prod.voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.fixedNetVoiceAccess_Product.accessNumber[0].localNumber
                        //     };
                        //     c.number = new MobileNumber()
                        //     {
                        //         NDC = prod.voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.fixedNetVoiceAccess_Product.accessNumber[0].areaCode,
                        //         MSISDN = prod.voice_ProductOfferingOccurrence.fixedNetVoice_ProductBundle.fixedNetVoiceAccess_Product.accessNumber[0].localNumber
                        //     };
                        // }
                        // c.Contracts[0].Msisdn = c.number == null ? Defaults.NA : c.number.ToString();
                    }
                    else if (responseObject.syncFixedNetGetCustomerData[0].responseStatus.backendHint != null)
                    {
                        throw new EasyException(ErrorCodes.Parser.DslCustomerLoginFailed, responseObject.syncFixedNetGetCustomerData[0].responseStatus.backendHint.hintText);
                    }
                    else if (responseObject.syncFixedNetGetCustomerData[0].responseStatus.error != null)
                    {
                        throw new EasyException(ErrorCodes.Parser.DslCustomerLoginFailed, responseObject.syncFixedNetGetCustomerData[0].responseStatus.error.errorNumber);
                    }

                    await this.bus.Publish(response);
                }
                else
                {
                    xmlSerializer = new XmlSerializer(typeof(CustomerLoginErrorEnglishDSL));
                    var responseObject = (CustomerLoginErrorEnglishDSL)xmlSerializer.Deserialize(ms);
                    throw new EasyException(ErrorCodes.Parser.GeneralParserRequestError, responseObject.error.errorText);
                }
                // end using ms
            }
            catch (EasyException ex)
            {
                response.Process.AppendError(ex);
                this.logger.LogError(ex.ToString());
            }
            catch (Exception ex)
            {
                response.Process.AppendError(new EasyException(ErrorCodes.Parser.GeneralParserError, ex.ToString()));
                this.logger.LogError(ex.ToString());
            }

            await this.bus.Publish(response);
        }

        private ProcessDTO MapToProcessDTO(ResponseVfGroupGet responseVfGroup, SubHandyVf subHandy, OperationContext operationContext)
        {
            CustomerDTO customerDTO = operationContext.Model as CustomerDTO;
            BrandDTO brand = this.GetBrandInformation();
            List<VodafoneProductSub> moeglicherTarifs = this.ParseTarifs(subHandy.SubHandy.Tarife);

            VodafoneProductSub productSub = VodafoneProductSub.Parse(subHandy.SubHandy.Vertragsdaten.Tarifoption);
            List<string> filteredTarifsIds = moeglicherTarifs.Where(x => x.Id == productSub.Id).Select(x => x.Id).ToList();

            ProductDTO bookedProduct = brand.Products.Where(product => filteredTarifsIds.Contains(product.Id)).FirstOrDefault();
            List<ProductDTO> bookableProducts = this.GetBookableProducts(moeglicherTarifs, brand.Products);

            return new ProcessDTO
            {
                Id = operationContext.Id,
                Creator = operationContext.PrincipalDTO.IdentityName,
                Created = DateTime.Now,
                BusinessCase = EBusinessCase.login,
                Customer = new CustomerDTO
                {
                    Firstname = subHandy.SubHandy.Kundendaten.Kundenadresse.Vorname,
                    Surname = subHandy.SubHandy.Kundendaten.Kundenadresse.Name,
                    Login = customerDTO.Login,
                    Email = subHandy.SubHandy.Kundendaten.Kundenadresse.EmailAdresse,
                    Password = subHandy.SubHandy.Kennwort,
                    CustomerId = subHandy.SubHandy.Kundendaten.Kundennummer,
                    Market = EMarket.PUC,
                    Salutation = subHandy.SubHandy.Kundendaten.Kundenadresse.Anrede == "Herr" ? ESalutation.male : ESalutation.female,
                    Contracts = new List<ContractDTO>
                    {
                        new ContractDTO
                        {
                            Created = DateTime.Now,
                            Msisdn = responseVfGroup.data.sharingGroupInformationList.groups[0].members[0].subscriberNumber.MSISDN,
                            ContractId = subHandy.SubHandy.ContractId,
                            BookableProducts = bookableProducts,
                            BookedProduct = bookedProduct,
                            ContractStartDate = subHandy.SubHandy.weitereVertragsdaten.VertragsbeginnnDate.Value,
                        }
                    }
                }
            };
        }

        private BrandDTO GetBrandInformation()
        {
            EasyContainer vfBase = ContainerContext.Current.Configuration.Global.Containers.Where(connection => connection.Key == Containers.Vodafone).First();
            NetResult res = NetHelper.Run(new NetRequest()
            {
                Method = HttpMethod.Get,
                Url = $"{vfBase.Url}/portfolio",
                Headers = new Dictionary<string, string>
                {
                    {
                        HttpHeaders.Authorization,
                        $"{AuthTypes.Bearer} {EasyPrincipal.GetSystem().GetToken()}"
                    }
                },
            });

            return JsonConvert.DeserializeObject<BrandDTO>(res.Raw);
        }

        private List<ProductDTO> GetBookableProducts(List<VodafoneProductSub> moeglicherTarifs, List<ProductDTO> products)
        {
            List<ProductDTO> productsDTO = new List<ProductDTO>();

            foreach (ProductDTO product in products)
            {
                if (moeglicherTarifs.Any(tarif => tarif.Id == product.Id))
                {
                    productsDTO.Add(product);
                }
            }

            return productsDTO;
        }

        private List<VodafoneProductSub> ParseTarifs(List<MoeglicherTarif> moeglicherTarifs) => moeglicherTarifs
                .Select(tarif => VodafoneProductSub.Parse(tarif.Tarif))
                .ToList();
    }
}

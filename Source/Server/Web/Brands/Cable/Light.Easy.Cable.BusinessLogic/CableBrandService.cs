namespace Light.Easy.Cable.BusinessLogic
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Cable.BusinessLogic.Abstractions;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Store.Web;
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Cable.Domain.Request;
    using Light.Easy.Cable.Domain.Response;
    using Light.Easy.Web.Otelo.Domain.Response;
    using System.Threading.Tasks;
    using System;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Microsoft.Extensions.Logging;
    using Light.Easy.Domain.Shared.Error;
    using static Light.Easy.Domain.Common.Constants;
    using Light.Easy.Domain.Messaging.Abstractions;
    using System.Linq;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using MassTransit;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Messaging.Services;
    using AutoMapper;
    using System.Collections.Generic;
    using Microsoft.AspNetCore.Http;
    using System.Security.Claims;

    public class CableBrandService : ICableService
    {
        readonly IBrandApiService brandApiService;
        readonly IStoreWebService storeWebService;
        private readonly IBookingService bookingService;
        private readonly IBus bus;
        readonly ICache cache;
        private readonly ILogger<CableBrandService> logger;
        private readonly IMapper mapper;
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly JournalBusService journalService;

        public CableBrandService(IBrandApiService brandApiService, IStoreWebService storeWebService, IBookingService bookingService, IBus bus, ICache cache,
            ILogger<CableBrandService> logger, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            this.brandApiService = brandApiService;
            this.storeWebService = storeWebService;
            this.bookingService = bookingService;
            this.bus = bus;
            this.cache = cache;
            this.logger = logger;
            this.mapper = mapper;
            this.httpContextAccessor = httpContextAccessor;
            this.journalService = new JournalBusService(this.bus);
        }

        public async Task<BrandDTO> GetPortfolioAsync(OperationContext context)
        {
            BrandDTO brand = new BrandDTO() { Id = ContainerContext.Current.Configuration.AppKey };

            brand = await this.cache.GetObjectAsync<BrandDTO>(brand);

            if (brand == null)
            {
                brand = this.storeWebService.GetBrandPortfolio(ContainerContext.Current.Configuration.AppKey);

                var prod = this.brandApiService.Run<PortfolioResponse, PortfolioRoot>(this.PrepareRequest(new PortfolioRequest() { Operation = context }));

                await this.cache.SetObjectAsync(brand.Key, brand);
            }

            return brand;
        }

        public ApiPortfolio GetPortfolio(OperationContext context)
        {
            var prod = this.brandApiService.Run<PortfolioApiResponse, ApiPortfolio>(this.PrepareRequest(new PortfolioRequest() { Operation = context }));
            return prod.Data;
        }
        public ServiceAddresses GetAddress(OperationContext context)
        {
            var adr = this.brandApiService.Run<AddressResponse, ServiceAddresses>(this.PrepareRequest(new AddressRequest(context)));

            return adr.Data;
        }

        public Marketability GetMarketability(OperationContext context)
        {
            var adr = this.brandApiService.Run<MarketabilityResponse, Marketability>(this.PrepareRequest(new MarketabilityRequest(context)));

            return adr.Data;
        }

        public object GetAttachments(OperationContext context)
        {
            //return this.brandApiService.RunHttpClient(this.PrepareRequest(new AttachmentRequest(context)));
            var attachment = this.brandApiService.Run<ContractSummaryResponse, ContractSummary>(this.PrepareRequest(new AttachmentRequest(context)));
            return attachment.Data;
        }

        public DocumentDTO ContractSummary(OperationContext context)
        {
            var prod = this.brandApiService.Run<ContractSummaryResponse, ContractSummary>(this.PrepareRequest(new ContractSummaryRequest(context)));

            return new DocumentDTO();
        }

        /// <summary>
        /// Dummy method for further development
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        IApiRequest PrepareRequest(IApiRequest request)
        {
            return request;
        }

        public Task<ProcessDTO> GetCustomerAsync(OperationContext context) => throw new NotSupportedException(); // We dont have get customer for cable

        /*
        OrderDocumentsRequestModel PrintFromActivation(
           ActivationProcess proc,
           Data.Models.ActivationOrder order,
           ProcessStatus status,
           ProcessStatus availabilityStatus)
        {
            var brandConfig = Light.Trustlight.Core.Configuration.TrustlightSettings.Current.Brands
                .Where(x => x.key == BrandKeys.Kabel)
                .First();

            if (proc.customer == null)
                proc.customer = JsonConvert.DeserializeObject<ActivationCustomer>(proc.model);

            if (string.IsNullOrEmpty(proc.customer.address.nre))
            {
                proc.customer.address.nre = null;
            }

            var sel = this.GetSelection(order);

            var stepAvailability = availabilityStatus.steps
                .Where(x => x.brandKey == this.key && x.type == ERequestType.checkAvailability).First();
            var stepAddress = availabilityStatus.steps
                .Where(x => x.brandKey == this.key && x.type == ERequestType.serviceAddress).First();
            var answerAddress = JsonConvert.DeserializeObject<AnswerInfo>(stepAddress.message);
            var answerAvailability = JsonConvert.DeserializeObject<Brand.Models.json.cable.AvailabilityResponseJson>(stepAvailability.message);

            var prods = answerAvailability.products.Where(x => sel.children.Select(y => y.id).Contains(x.productId)).ToList();

            bool unityProduct = false;
            int? unitySalesID = null;


            prods.ForEach(x =>
            {
                if (x.businessUnitId.Contains("UME"))
                {
                    unityProduct = true;
                    unitySalesID = int.Parse(this.appContext.user.UnitySalesId);
                }
            });


            if (prods == null)
            {
                throw new TrustlightException(Errors.Api.ServiceAddressProductMissing, "Tarif nicht buchbar");
            }

            OrderDocumentsRequestModel m = new OrderDocumentsRequestModel()
            {
                method = HttpMethod.Post,
                Current = new OrderRootDocumentsResponse()
                {
                    order = new OrderOptions()
                    {
                        cable = new CableOptions()
                        {
                            vendorIdentification = new VendorOptions() { vendorVpkn = this.appContext.user.vpkn, salesId = (unityProduct ? unitySalesID : null) },
                            Private = new PrivateOptions()
                            {
                                customer = new CustomerOptions()
                                {
                                    addressId = answerAddress.Id,
                                    person = new PersonOptions()
                                    {
                                        name = new NameOptions()
                                        {
                                            salutation = proc.customer.salutation == ESalutation.mr ? EAnrede.Herr.ToString() : EAnrede.Frau.ToString(),
                                            firstName = proc.customer.firstname,
                                            lastName = proc.customer.surname
                                        },
                                        email = proc.customer.email,
                                        birthday = proc.customer.birthday.ToString(Defaults.DefaultDateFormatIso),
                                        phoneNumbers = new PhoneNumbersOptions()
                                        {
                                            callBackTime = proc.customer.delivery.callbackTime == String.Empty || proc.customer.delivery.callbackTime == "0:0" ? "No Time for Call" : proc.customer.delivery.callbackTime
                                        },
                                    },
                                    billing = new BillingOptions()
                                    {
                                        billingAddress = new BillingAddressOptions()
                                        {
                                            name = new NameOptions()
                                            {
                                                salutation = proc.customer.salutation == ESalutation.mr ? EAnrede.Herr.ToString() : EAnrede.Frau.ToString(),
                                                firstName = proc.customer.firstname,
                                                lastName = proc.customer.surname
                                            },
                                            address = new AddressOptions()
                                            {
                                                zipcode = answerAvailability.address.zip,
                                                city = answerAvailability.address.city,
                                                street = answerAvailability.address.street,
                                                houseNumber = answerAvailability.address.nr,
                                                houseNumberExtra = string.IsNullOrEmpty(answerAvailability.address.nre) ? null : answerAvailability.address.nre,
                                                district = string.IsNullOrEmpty(answerAddress.Mref) ? Defaults.NA : answerAddress.Mref
                                            }
                                        },
                                        accountHolder = new AccountHolderOptions()
                                        {
                                            name = new NameOptions()
                                            {
                                                salutation = proc.customer.salutation == ESalutation.mr ? EAnrede.Herr.ToString() : EAnrede.Frau.ToString(),
                                                firstName = proc.customer.firstname,
                                                lastName = proc.customer.surname
                                            },
                                            address = new AddressOptions()
                                            {
                                                zipcode = proc.customer.address.zip,
                                                city = proc.customer.address.city,
                                                street = proc.customer.address.street,
                                                houseNumber = proc.customer.address.nr,
                                                district = string.IsNullOrEmpty(answerAddress.Mref) ? Defaults.NA : answerAddress.Mref
                                            },
                                            email = proc.customer.email,
                                        },
                                        payment = new PaymentOptions()
                                        {
                                            iban = proc.customer.payment.iban,
                                            mandateType = EMandateType.PAPER.ToString(),
                                        }
                                    },
                                    delivery = new DeliveryOptions()
                                    {
                                        deliveryDate = proc.customer.delivery.deliveryDate.ToString(Defaults.DefaultDateFormatIso)
                                    }
                                },
                                selection = new SelectionOptions()
                                {
                                    portfolio = new List<ElementsOptions>() { }
                                }
                            }
                        },
                        agreements = new AgreementsOptions()
                        {
                            readAgb = true,
                            contractSummary = Light.Trustlight.Core.Configuration.TrustlightSettings.Current.AppMode == Trustlight.Core.Configuration.ETrustlightAppMode.Production ? null : new ContractSummary()
                            {
                                readContractSummary = true,
                                contractSummaryId = Guid.NewGuid().ToString()
                            }
                        }
                    }
                }
            };

            foreach (var p in prods)
                m.Current.order.cable.Private.selection.portfolio.Add(
                        new ElementsOptions()
                        {
                            metaname = p.productId,
                            selected = Wrapper.ElementSelected,
                            available = true,
                            prices = answerAvailability.products.Where(x => x.productId == p.productId).First().prices,
                        });

            ApplyElements(proc, order, m.Current.order.cable.Private.selection, answerAvailability);

            if (proc.customer.delivery.tel.telType == ETelType.mobile)
                m.Current.order.cable.Private.customer.person.phoneNumbers.mobilePhoneNumber =
                    new PhoneNumber()
                    {
                        areaCode = proc.customer.delivery.tel.prefix.CheckLeadingZero(),
                        extension = proc.customer.delivery.tel.number
                    };
            else
                m.Current.order.cable.Private.customer.person.phoneNumbers.privatePhoneNumber =
                    new PhoneNumber()
                    {
                        areaCode = proc.customer.delivery.tel.prefix.CheckLeadingZero(),
                        extension = proc.customer.delivery.tel.number
                    };

            m.Current.order.cable.Private.customer.delivery.deliveryAddress = new DeliveryAddressOptions()
            {
                name = proc.customer.deliveryType == EActionAddressType.differentAddress ?
                new NameOptions()
                {
                    salutation = proc.customer.delivery.person.salutation == ESalutation.mr ? EAnrede.Herr.ToString() : EAnrede.Frau.ToString(),
                    firstName = proc.customer.delivery.person.firstname,
                    lastName = proc.customer.delivery.person.surname
                } :
                 new NameOptions()
                 {
                     salutation = proc.customer.salutation == ESalutation.mr ? EAnrede.Herr.ToString() : EAnrede.Frau.ToString(),
                     firstName = proc.customer.firstname,
                     lastName = proc.customer.surname
                 }
                ,
                postalAddress = proc.customer.deliveryType == EActionAddressType.differentAddress ?
                    new AddressOptions()
                    {
                        zipcode = proc.customer.delivery.address.zip,
                        city = proc.customer.delivery.address.city,
                        street = proc.customer.delivery.address.street,
                        houseNumber = proc.customer.delivery.address.nr,
                        houseNumberExtra = string.IsNullOrEmpty(proc.customer.delivery.address.nre) ? null : proc.customer.delivery.address.nre,
                        district = string.IsNullOrEmpty(answerAddress.Mref) ? Defaults.NA : answerAddress.Mref
                    }
                    : new AddressOptions()
                    {
                        zipcode = proc.customer.address.zip,
                        city = proc.customer.address.city,
                        street = proc.customer.address.street,
                        houseNumber = proc.customer.address.nr,
                        houseNumberExtra = string.IsNullOrEmpty(proc.customer.address.nre) ? null : proc.customer.address.nre,
                        district = string.IsNullOrEmpty(answerAddress.Mref) ? Defaults.NA : answerAddress.Mref
                    },
            };

            return m;
        }
        */

        /// <summary>
        /// We need to make a Print call to Cable.API here
        /// </summary>
        /// <param name="context"></param>
        /// <param name="addr"></param>
        /// <returns></returns>
        public async Task<OrderDTO> InitiateAsync(OperationContext context)
        {
            ProcessDTO process = context.Model as ProcessDTO;

            this.ValidateProcess(process, context.Principal);

            process = await this.bookingService.Auto(process);

            // await this.dealerCache.Init(context.Principal);

            OrderDTO currentOrder = process.Orders[0]; //await this.bookingService.GetOrderAsync(model.id);

            currentOrder.Customer = process.Customer;

            OrderBase orderBase = this.mapper.Map<OrderBase>(currentOrder);

            var answerAvailability = this.GetAddress(new OperationContext()
            {
                Model = currentOrder.Customer.Address
                //{
                //    City = currentOrder.Customer.Delivery.address.City,
                //    Zip = currentOrder.Customer.Delivery.address.Zip,
                //    Street = currentOrder.Customer.Delivery.address.Street,
                //    Nr = currentOrder.Customer.Delivery.address.Nr
                //}
            });

            orderBase.order.cable.Private.customer.addressId = answerAvailability.serviceAddresses[0].addressId;
            orderBase.order.cable.Private.customer.billing.billingAddress.address = new Address()
            {
                Zip = answerAvailability.serviceAddresses[0].Zip,
                City = answerAvailability.serviceAddresses[0].City,
                Street = answerAvailability.serviceAddresses[0].Street,
                Nr = answerAvailability.serviceAddresses[0].Nr,
                // houseNumberExtra = string.IsNullOrEmpty(answerAvailability.address.nre) ? null : answerAvailability.address.nre,
                District = string.IsNullOrEmpty(answerAvailability.serviceAddresses[0].District) ? Defaults.NA : answerAvailability.serviceAddresses[0].District
            };

            orderBase.order.cable.Private.customer.billing.accountHolder.address.District = string.IsNullOrEmpty(answerAvailability.serviceAddresses[0].District) ? Defaults.NA : answerAvailability.serviceAddresses[0].District;

            IApiResponse<OrderResponse> result = this.brandApiService.Run<OrderResponseModel, OrderResponse>(this.PrepareRequest(new OrderRequest(new OperationContext() { Model = orderBase })));
            if (!result.Ok)
            {
                throw new EasyException(ErrorCodes.Booking.InitiateFailed, result.Error);
            }


            // IApiResponse<OrderInitiated> resultInitiate = this.ActivationIntiate(context.Clone(currentOrder));

            // TODO what is next?

            //context.Model = new Domain.Model.Document.Document(currentOrder)
            //{
            //    processId = resultInitiate.Data.ProcessId
            //    //login = new CustomerLogin()
            //    //{
            //    //    Username = model.Config.Msisdn
            //    //}
            //};

            //IApiResponse<Domain.Model.Document.Document> resultDocument = this.Document(context);

            //if (!resultDocument.Ok)
            //{
            //    throw new EasyException(ErrorCodes.Booking.DocumentFailed, resultInitiate.Error);
            //}

            /*
            // append info to document
            resultDocument.Data.Name = $"{ContainerContext.Current.Configuration.AppKey}-{model.ActivationType}-{context.Principal.Identity.Name}-{DateTime.Now.ToString(Defaults.UniqueDateTime)}.pdf";
            resultDocument.Data.Type = EDocumentType.contract | EDocumentType.contractsummary;

            IRequestClient<IBlobFileUploadRequest> client = this.bus.CreateRequestClient<IBlobFileUploadRequest>();
            byte[] bytes = Convert.FromBase64String(resultDocument.Data.Content);

            using RequestHandle<IBlobFileUploadRequest> request = client.Create(new
            {
                ContainerName = BlobContainers.Contracts,
                BlobName = resultDocument.Data.Name,
                ContentType = "application/pdf",
                Data = bytes
            });

            try
            {
                Response<IBlobFileUploadResponse<string>> response = await request.GetResponse<IBlobFileUploadResponse<string>>();
                string savedId = response.Message.Id;
            }
            catch (Exception e)
            {
                this.logger.LogError(e.ToString());
            }

            try
            {
                currentOrder = await this.bookingService.AddDocumentToOrderAsync(new AddDocumentToOrder()
                {
                    orderId = model.Id,
                    document = resultDocument.Data,
                    username = context.Principal.Username
                });

                // for easy3 we have to deliver the document as base64
                DocumentDTO doc = currentOrder.Documents.Where(x => x.Name == resultDocument.Data.Name).FirstOrDefault();
                doc.content = resultDocument.Data.Content;
                currentOrder.Documents = new System.Collections.Generic.List<DocumentDTO>()
                {
                    doc
                };
            }
            catch (Exception e)
            {
                throw new EasyException(ErrorCodes.Booking.DocumentOrder, e);
            }

            await this.bookingService.AddContractToOrderAsync(currentOrder, (c) =>
            {
                c.RemoteProcessId = result.Data.ProcessId;
                // c.Msisdn = model.Config.Msisdn;
            });

            currentOrder.Products = null;

            await this.PublishJournalAsync(context, ERequestState.done, EJournalType.bookingPrint, $"{currentOrder.ActivationType}/{model.Config.Msisdn}");
         */

            return currentOrder;
        }

        public Task<ContractDTO> ConfirmAsync(OperationContext context) => throw new NotImplementedException(); // TODO implement

        private void ValidateProcess(ProcessDTO process, EasyPrincipal user) // TODO additonal validations here ?
        {
            process.Created = DateTime.Now;
            process.Creator = user.Identity.Name;

            if (process.Orders != null)
            {
                process.Orders.ForEach(x =>
                {
                    x.Created = DateTime.Now;
                    x.Creator = user.Identity.Name;
                });
            }
        }

        private Task PublishJournalAsync(OperationContext context,
          ERequestState status,
          EJournalType type,
          string text)
        {
            return Task.Run(() =>
            {
                this.PublishJournal(context, status, type, text);
            });
        }

        private void PublishJournal(OperationContext context,
            ERequestState status,
            EJournalType type,
            string text)
        {

            this.journalService.Publish(context.Principal, new Easy.Domain.Shared.Messaging.JournalBusRequest()
            {
                Username = context.Principal.Username,
                Container = ContainerContext.Current.Configuration.AppKey,
                Status = status,
                OperationId = context.Id,
                Type = type,
                Text = text
            });
        }

        //private IApiResponse<OrderInitiated> ActivationIntiate(OperationContext operation)
        //{
        //    OrderDTO data = operation.Model as OrderDTO;

        //    AuthToken token = null;

        //    if (data.ActivationType == EActivationType.updateContract
        //        || data.ActivationType == EActivationType.belatedPorting
        //        || data.ActivationType == EActivationType.bookService
        //        || data.ActivationType == EActivationType.removeService)
        //    {
        //        Task<AuthToken> t = this.tokenRepository.Get(operation.Clone(new Easy.Domain.Shared.Models.CustomerLogin() { Username = data.Config.Msisdn }));
        //        t.Wait();
        //        token = t.Result;
        //    }

        //    ActivationInitiateRequest request = new ActivationInitiateRequest(operation, this.dealerCache.epmPortfolio, data.Customer);

        //    return this.brandApiService.Run<ActivationInitiateResponse, OrderInitiated>(this.PrepareRequest(request, token));
        //}

    }
}

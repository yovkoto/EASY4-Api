namespace Light.Easy.Tivano.BusinessLogic
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Domain.Messaging.Services;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Osf.BusinessLogic;
    using Light.Easy.Store.Web;
    using Light.Easy.Tivano.BusinessLogic.Abstractions;
    using Light.Easy.Tivano.Domain.Request;
    using Light.Easy.Tivano.Domain.Response;
    using Light.Easy.Web.Support.Abstractions;
    using Light.Easy.Web.Support.Domain.Models;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using static Light.Easy.Core.Storage.Azure.Domain.Constants;
    using static Light.Easy.Domain.Common.Constants;

    public class TivanoBrandService : BaseService, ITivanoService
    {
        private readonly IBrandApiService brandApiService;
        private readonly IStoreWebService storeWebService;
        private readonly ILogger logger;
        private readonly IBookingService bookingService;
        private readonly ICache cache;
        private readonly IBus bus;
        private readonly JournalBusService journalService;
        private readonly TivanoCache brandCache;
        private readonly ITmBaseService trnManagerService;

        private ContainerCache containerCache;

        public TivanoBrandService(IBrandApiService brandApiService, IStoreWebService storeWebService, ILogger<TivanoBrandService> logger, IBookingService bookingService, ICache cache, IBus bus, ITmBaseService trnManagerService)
        {
            this.brandApiService = brandApiService;
            this.storeWebService = storeWebService;
            this.logger = logger;
            this.cache = cache;
            this.bookingService = bookingService;
            this.bus = bus;
            this.containerCache = new ContainerCache(this.cache);
            this.journalService = new JournalBusService(this.bus);
            this.brandCache = new TivanoCache(cache, storeWebService, logger);
            this.trnManagerService = trnManagerService;
        }

        public async Task<AvailabilityResponseRaw> GetAvailabilityAsync(OperationContext operation)
        {
            IApiResponse<AvailabilityResponseRaw> res = await this.brandApiService.RunAsync<AvailabilityProductsResponse, AvailabilityResponseRaw>(this.PrepareRequest(new GetAvailabilityRequest(operation)));

            return res.Data;
        }

        public async Task<ActivationOrderPrintResponseRaw> InitiateAsync(OperationContext context)
        {
            OrderInitiateDTO model = context.Model as OrderInitiateDTO;
            var process = await this.bookingService.Initiate(model.OrderId);
            ActivationOrderPrintResponseRaw resFinal = new ActivationOrderPrintResponseRaw();

            // new Table in E4 introduced: OrderHistory - will take care of the good old orderHistory2
            try
            {
                var order = process.Orders.First(x => x.BrandId == BrandKeys.Tivano);

                IApiResponse<ActivationOrderPrintResponseRaw> res = await this.brandApiService.RunAsync<ActivationOrderPrintResponse, ActivationOrderPrintResponseRaw>(
                    this.PrepareRequest(new ActivationOrderPrintRequest(context, process, this.brandCache.Data)));

                if (res.Data != null && res.Data.OrderStatus != null && !string.IsNullOrEmpty(res.Data.OrderStatus.ExternalId))
                {
                    IApiResponse<ActivationOrderPrintResponseRaw> resPDF = await this.brandApiService.RunAsync<ActivationOrderPrintResponse, ActivationOrderPrintResponseRaw>(
                        this.PrepareRequest(new ActivationOrderGetDocument(context, process, res.Data.OrderStatus.ExternalId)));

                    if (resPDF.Data != null && resPDF.Data.Pdf != null && resPDF.Data.Pdf.Length > 0)
                    {
                        resPDF.Data.PdfName = $"{ContainerContext.Current.Configuration.AppKey}-{process.Current.ActivationType}-{context.Principal.Identity.Name}-{DateTime.Now.ToString(Defaults.UniqueDateTime)}.pdf";
                        resFinal.Pdf = resPDF.Data.Pdf;
                        resFinal.PdfName = resPDF.Data.PdfName;

                        await this.SaveDocuments(order, context.Principal, resPDF.Data);

                        await this.bookingService.AddContractToOrderAsync(order, (c) =>
                        {
                            c.ContractId = res.Data.OrderStatus.Barcode;
                            c.ExternalId = res.Data.OrderStatus.ExternalId;
                        });

                        await this.PublishJournalAsync(context.Id, context.Principal, ERequestState.done, EJournalType.BookingPrint, $"{order.ActivationType}/{res.Data.OrderStatus.ExternalId}");
                    }
                    else if (resPDF.Data.Error != null)
                    {
                        ActivationOrderPrintResponseRaw resTemp = new ActivationOrderPrintResponseRaw();
                        resFinal.Error = resPDF.Data.Error;
                    }
                }
                else if (res.Data.Error != null && res.Data.Error.Item != null)
                {
                    ActivationOrderPrintResponseRaw resTemp = new ActivationOrderPrintResponseRaw();
                    resFinal.Error = res.Data.Error;
                }
            }
            catch (Exception ex)
            {
                this.logger.LogError($"Problem with init Order:{context.Id}{ex.Message}/{ex}");

                await this.PublishJournalAsync(
                    context.Id,
                    context.Principal,
                    ERequestState.failed,
                    EJournalType.Exception,
                    $"error{context.Id}{ex.Message}/{ex}");

                throw ex;
            }

            return resFinal;
        }

        // maybe we will have
        public Task<ProcessDTO> GetCustomerAsync(OperationContext context) => throw new NotImplementedException();

        // maybe we will have
        public Task<BrandDTO> GetPortfolioAsync(OperationContext context) => throw new NotImplementedException();

        Task<OrderDTO> IBrandContainerService.InitiateAsync(OperationContext context) => throw new NotImplementedException();

        public async Task<ContractDTO> ConfirmAsync(OperationContext context)
        {
            OrderInitiateDTO model = context.Model as OrderInitiateDTO;
            OrderDTO order = await this.bookingService.GetOrderAsync(model.OrderId);
            if (order == null)
            {
                throw new EasyException(ErrorCodes.Booking.OrderNotExist);
            }

            IApiResponse<ActivationOrderActivateResponseRaw> res = await this.brandApiService.RunAsync<ActivationOrderActivateResponse, ActivationOrderActivateResponseRaw>(
               this.PrepareRequest(new ActivationOrderActivateRequest(context, order.Contract.ExternalId)));

            // in tivano the contracts is activate upon our easy step print actually
            // in step activate it is basically the same response like step print sadly, or an error for cleared order
            if (res.Data != null && res.Data.OrderStatus != null && !string.IsNullOrEmpty(res.Data.OrderStatus.ExternalId))
            {
                res.Data.ExternalId = order.Contract.ExternalId;
                res.Data.ContractId = order.Contract.ContractId;

                order.Contract = await this.bookingService.ConfirmContractAsync(order.Contract);
                await this.PublishJournalAsync(context.Id, context.Principal, ERequestState.done, EJournalType.BookingConfirm, $"BNT {order.Contract.ContractId}");
            }
            else if (res.Data.Error != null && res.Data.Error.Message != null)
            {
                await this.PublishJournalAsync(context.Id, context.Principal, ERequestState.failed, EJournalType.BookingConfirm, $"BNT {res.Data.Error.ToString()}");
                throw new EasyException(ErrorCodes.Booking.ConfirmFailed, res.Data.Error.ToString());
            }

            return order.Contract;
        }

        private async Task SaveDocuments(
           OrderDTO target,
           EasyPrincipal principal,
           ActivationOrderPrintResponseRaw res)
        {
            target.Documents ??= new System.Collections.Generic.List<DocumentDTO>();

            string fileName = $"{DateTime.Now.ToString(Defaults.UniqueDateTime)}_{res.PdfName}";

            await this.bus.Publish<IBlobFileUploadRequest>(new
            {
                ContainerName = BlobContainerNames.Contracts,
                BlobName = fileName,
                ContentType = "application/pdf",
                Data = res.Pdf
            });

            await this.bookingService.AddDocumentToOrderAsync(new AddDocumentToOrder()
            {
                orderId = target.Id,
                document = new Easy.Domain.Shared.Models.Document
                {
                    Name = res.PdfName,
                    Type = EDocumentType.contract,
                    Content = Convert.ToBase64String(res.Pdf),
                    ContentType = "application/pdf"
                },
                username = principal.Username
            });

            target.Documents.Add(new DocumentDTO()
            {
                Name = res.PdfName,
                Content = Convert.ToBase64String(res.Pdf)
            });

            // add transaction file to Transaction Manager
            await this.trnManagerService.AddTransactionFile(target.Id.ToString(), new FileModel()
            {
                Id = Guid.NewGuid().ToString(),
                Path = res?.PdfName,
                Name = res?.PdfName,
                DateTime = DateTime.UtcNow.ToString(),
                InitiateId = string.Empty,
                ConfirmId = string.Empty,
                Type = ETmFileType.contract,
                Status = ETmStatus.done,
            });
        }

        public Task PublishJournalAsync(
           Guid contextId,
           EasyPrincipal principal,
           ERequestState status,
           EJournalType type,
           string text)
        {
            return Task.Run(() =>
            {
                this.PublishJournal(contextId, principal, status, type, text);
            });
        }

        private void PublishJournal(
            Guid contextId,
            EasyPrincipal principal,
            ERequestState status,
            EJournalType type,
            string text)
        {
            this.journalService.Publish(principal, new Easy.Domain.Shared.Messaging.JournalBusRequest()
            {
                Username = principal.Username,
                Container = ContainerContext.Current.Configuration.AppKey,
                Status = status,
                OperationId = contextId,
                Type = type,
                Text = text
            });
        }

    }
}

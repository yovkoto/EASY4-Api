namespace Light.Easy.Fibre.BusinessLogic.Clients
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
    using Light.Easy.Fibre.Domain.Classes.DTO.External.Requests;
    using Light.Easy.Fibre.Domain.Classes.DTO.External.Responses;
    using Light.Easy.Fibre.Domain.Classes.DTO.External.Responses.ValidateOrderConstraints;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Store.Web;
    using Light.Easy.Tivano.BusinessLogic;
    using Light.Easy.Tivano.BusinessLogic.Abstractions;
    using Light.Easy.Tivano.Domain.Response;
    using Light.Easy.Web.Support.Abstractions;
    using Light.Easy.Web.Support.Domain.Models;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using static Light.Easy.Core.Storage.Azure.Domain.Constants;
    using static Light.Easy.Domain.Common.Constants;

    public class TivanoBrandServiceClient : BaseClient, ITivanoBrandServiceClient
    {
        private readonly IBrandApiService brandApiService;
        private readonly IStoreWebService storeWebService;
        private readonly ILogger logger;
        private readonly IBookingService bookingService;
        private readonly ICache cache;
        private readonly IBus bus;
        private readonly JournalBusService journalService;
        private readonly FibreCache brandCache;
        private readonly ITmBaseService trnManagerService;

        public TivanoBrandServiceClient(IBrandApiService brandApiService, IStoreWebService storeWebService, ILogger<TivanoBrandServiceClient> logger, IBookingService bookingService, ICache cache, IBus bus, ITmBaseService trnManagerService)
        {
            this.brandApiService = brandApiService;
            this.storeWebService = storeWebService;
            this.logger = logger;
            this.cache = cache;
            this.bookingService = bookingService;
            this.bus = bus;
            journalService = new JournalBusService(this.bus);
            brandCache = new FibreCache(this.cache, this.storeWebService, this.logger);
            this.trnManagerService = trnManagerService;
        }

        public async Task<AvailabilityResponseRaw> GetAvailabilityAsync(OperationContext operation)
        {
            var response = await brandApiService.RunAsync<AvailabilityProductsResponse, AvailabilityResponseRaw>(this.PrepareRequest(new GetAvailabilityRequest(operation)));

            return response.Data;
        }

        public async Task<ValidateOrderConstraintsReponseRaw> ValidateOrderConstraintsAsync(OperationContext operation)
        {
            var response = await brandApiService.RunAsync<ValidateOrderConstraintsExternalResponse, ValidateOrderConstraintsReponseRaw>(this.PrepareRequest(new ValidateOrderConstraintsApiRequest(operation)));

            return response.Data;
        }

        public async Task<ActivationOrderPrintResponseRaw> InitiateAsync(OperationContext context)
        {
            var model = context.Model as OrderInitiateDTO;
            var process = await bookingService.Initiate(model.OrderId);
            var resFinal = new ActivationOrderPrintResponseRaw();

            try
            {
                var order = process.Orders.FirstOrDefault(x => x.BrandId == BrandKeys.Tivano);
                if (order == null)
                {
                    logger.LogWarning("Order not found for BrandId: {BrandId}", BrandKeys.Tivano);
                    resFinal.Error = new EasyException("Order not found for the given BrandId.");

                    return resFinal;
                }

                var res = await brandApiService.RunAsync<ActivationOrderPrintResponse, ActivationOrderPrintResponseRaw>(
                    PrepareRequest(new ActivationOrderPrintRequest(context, process, brandCache.Data)));

                if (string.IsNullOrEmpty(res.Data?.OrderStatus?.ExternalId))
                {
                    resFinal.Error = res.Data?.Error;
                    return resFinal;
                }

                var resPDF = await brandApiService.RunAsync<ActivationOrderPrintResponse, ActivationOrderPrintResponseRaw>(
                    PrepareRequest(new ActivationOrderGetDocument(context, process, res.Data.OrderStatus.ExternalId)));

                if (resPDF.Data?.Pdf?.Length > 0)
                {
                    await ProcessOrderAsync(order, context, process, res.Data.OrderStatus, resPDF.Data, resFinal);
                }
                else
                {
                    resFinal.Error = resPDF.Data?.Error;
                }
            }
            catch (Exception ex)
            {
                logger.LogError($"Problem with init Order:{context.Id}{ex.Message}/{ex}");

                await PublishJournalAsync(
                    context.Id,
                    context.Principal,
                    ERequestState.failed,
                    EJournalType.Exception,
                    $"error{context.Id}{ex.Message}/{ex}");


                throw;
            }

            return resFinal;
        }

        private async Task ProcessOrderAsync(OrderDTO order, OperationContext context, ProcessDTO process, OrderStatus status, ActivationOrderPrintResponseRaw pdfData, ActivationOrderPrintResponseRaw resFinal)
        {
            resFinal.Pdf = pdfData.Pdf;
            resFinal.PdfName = GeneratePdfName(process, context.Principal.Identity.Name);

            await SaveDocuments(order, context.Principal, pdfData);

            await bookingService.AddContractToOrderAsync(order, c =>
            {
                c.ContractId = status.Barcode;
                c.ExternalId = status.ExternalId;
            });

            await PublishJournalAsync(context.Id, context.Principal, ERequestState.done, EJournalType.BookingPrint, $"{order.ActivationType}/{status.ExternalId}");
        }

        private static string GeneratePdfName(ProcessDTO process, string userName)
        {
            return $"{ContainerContext.Current.Configuration.AppKey}-{process.Current.ActivationType}-{userName}-{DateTime.Now:yyyyMMddHHmmss}.pdf";
        }

        // maybe we will have
        public Task<ProcessDTO> GetCustomerAsync(OperationContext context) => throw new NotImplementedException();

        // maybe we will have
        public Task<BrandDTO> GetPortfolioAsync(OperationContext context) => throw new NotImplementedException();

        Task<OrderDTO> IBrandContainerService.InitiateAsync(OperationContext context) => throw new NotImplementedException();

        public async Task<ContractDTO> ConfirmAsync(OperationContext context)
        {
            OrderInitiateDTO model = context.Model as OrderInitiateDTO;
            OrderDTO order = await bookingService.GetOrderAsync(model.OrderId);
            if (order == null)
            {
                throw new EasyException(ErrorCodes.Booking.OrderNotExist);
            }

            IApiResponse<ActivationOrderActivateResponseRaw> res = await brandApiService.RunAsync<ActivationOrderActivateResponse, ActivationOrderActivateResponseRaw>(
               this.PrepareRequest(new ActivationOrderActivateRequest(context, order.Contract.ExternalId)));

            // in tivano the contracts is activate upon our easy step print actually
            // in step activate it is basically the same response like step print sadly, or an error for cleared order
            if (res.Data != null && res.Data.OrderStatus != null && !string.IsNullOrEmpty(res.Data.OrderStatus.ExternalId))
            {
                res.Data.ExternalId = order.Contract.ExternalId;
                res.Data.ContractId = order.Contract.ContractId;

                order.Contract = await bookingService.ConfirmContractAsync(order.Contract);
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
            target.Documents ??= new List<DocumentDTO>();

            string fileName = $"{DateTime.Now.ToString(Defaults.UniqueDateTime)}_{res.PdfName}";

            await bus.Publish<IBlobFileUploadRequest>(new
            {
                ContainerName = BlobContainerNames.Contracts,
                BlobName = fileName,
                ContentType = "application/pdf",
                Data = res.Pdf
            });

            await bookingService.AddDocumentToOrderAsync(new AddDocumentToOrder()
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
            //await this.trnManagerService.AddTransactionFile(target.Id.ToString(), new FileModel()
            //{
            //    Id = Guid.NewGuid().ToString(),
            //    Path = res?.PdfName,
            //    Name = res?.PdfName,
            //    DateTime = DateTime.UtcNow.ToString(),
            //    InitiateId = string.Empty,
            //    ConfirmId = string.Empty,
            //    Type = ETmFileType.contract,
            //    Status = ETmStatus.done,
            //});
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
                PublishJournal(contextId, principal, status, type, text);
            });
        }

        private void PublishJournal(
            Guid contextId,
            EasyPrincipal principal,
            ERequestState status,
            EJournalType type,
            string text)
        {
            journalService.Publish(principal, new Easy.Domain.Shared.Messaging.JournalBusRequest()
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

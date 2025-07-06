namespace Light.Easy.Gateway.Api.Controllers
{
    using Light.Easy.Booking.BusinessLogic;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain.Filter;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Log;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Models.Base;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Models.DTO.Booking;
    using MassTransit;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Threading.Tasks;
    using static Light.Easy.Core.Storage.Azure.Domain.Constants;

    [Route("[controller]")]
    public class BookingController : EasyBaseController
    {
        private readonly IBookingService bookingService;
        private readonly ILogger<BookingController> logger;
        private readonly IBrandApiService brandApiService;
        private readonly ICmSupportCache cmSupportCache;
        private readonly IBus bus;
        private readonly IHttpContextAccessor httpContextAccessor;

        public BookingController(
            IBookingService bookingService,
            IBrandApiService brandApiService,
            ILogger<BookingController> logger,
            ICmSupportCache cmSupportCache,
            IBus bus,
            IHttpContextAccessor httpContextAccessor)
        {
            this.bookingService = bookingService;
            this.logger = logger;
            this.brandApiService = brandApiService;
            this.cmSupportCache = cmSupportCache;
            this.bus = bus;
            this.httpContextAccessor = httpContextAccessor;
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> Synchronise([FromBody] OperationContextTyped<ProcessDTO> context)
        {
            return await EasyWrapper<ProcessDTO>.RunAutoAsync<ProcessDTO, OperationContextTyped<ProcessDTO>>(
                async () =>
                {
                    context.Principal = EasyPrincipal.FromContext(this.HttpContext);

                    this.logger.LogInformation($"synchronise booking by: {context.Principal.Username}");

                    context.GetModel().Creator = context.Principal.Username;

                    var process = context.GetModel(this.HttpContext);

                    var res = await this.bookingService.Auto(process);

                    try
                    {
                        await this.cmSupportCache.Process(context.GetModel());
                    }
                    catch (System.Exception e)
                    {
                        this.logger.LogError(e, "{type} - {message}\n{stackTrace} ", e.GetType().Name, e.Message, e.StackTrace);
                    }

                    return res;
                },
                context,
                null);
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> AddDocuments([FromBody] OperationContextTyped<OrderDocumentsDTO> context)
        {
            return await EasyWrapper<OrderDocumentsDTO>.RunAutoAsync<OrderDocumentsDTO, OperationContextTyped<OrderDocumentsDTO>>(
        async () =>
        {
            context.Principal = EasyPrincipal.FromContext(this.HttpContext);

            this.logger.LogInformation($"AddDocuemnts by: {context.Principal.Identity.Name}");

            var res = await this.bookingService.AddDocumentsToOrderAsync(context.Unwrap());

            res.Documents.ForEach(x =>
            {
                this.logger.Information($"Add document to order: {x.Name} -> {res.Id}", BookingService.GetLogContext(res.Id.ToString()));
            });

            return res;
        },
        context,
        null);
        }

        [HttpPut]
        [Route("~/[controller]/[action]/history")]
        public async Task<IActionResult> Order([FromBody] OperationContextTyped<OrderHistoryDTO> context)
        {
            return await EasyWrapper<OrderHistoryDTO>.RunAutoAsync(
            async () =>
            {
                context.Principal = EasyPrincipal.FromContext(this.HttpContext);

                OrderHistoryDTO contextModel = context.GetModel();

                this.logger.LogInformation($"Add history: {context.Principal.Identity.Name} - {contextModel.OrderId} = {contextModel.Type} with kibana id {contextModel.KId}");

                var ktmToken = EasyPrincipal.GetTokenValueFromContextAccessor(this.httpContextAccessor);

                this.logger.LogInformation($"Booking Controller: Publishing order history on bus, KTM token of sufficient length: {ktmToken.Length > 20}");

                var client = this.bus.CreateRequestClient<IOrderHistoryRequest>();

                using (var request = client.Create(new
                {
                    KTMToken = ktmToken,
                    OrderHistory = context.GetModel()
                }))
                {
                    var response = await request.GetResponse<IOrderHistoryResponse>();

                    return response.Message.OrderHistory;
                }
            },
            context,
            null);
        }

        [HttpGet]
        [Route("[action]/{id}")]
        public async Task<IActionResult> Order(Guid id)
        {
            return await EasyWrapper<OrderDTO>.RunAutoAsync<OrderDTO, object>(
        async () =>
        {
            this.logger.LogInformation($"Get order booking by: {id}");

            var o = await this.bookingService.GetOrderAsync(id);

            return o;
        },
        null,
        null);
        }

        [HttpGet]
        public async Task<IActionResult> Process([FromBody] OperationContextTyped<BaseModel<Guid>> context)
        {
            return await EasyWrapper<ProcessDTO>.RunAutoAsync<ProcessDTO, OperationContextTyped<BaseModel<Guid>>>(
        async () =>
        {
            context.Principal = EasyPrincipal.FromContext(this.HttpContext);

            this.logger.LogInformation($"Get order booking by: {context.Principal.Identity.Name} - {context.GetModel().Id}");

            return await this.bookingService.GetProcessAsync(context.GetModel().Id);
        },
        context,
        null);
        }

        /// <summary>
        /// This method is used in genereal to transfer some data from e3 to e4 for processes which are running on this side. e.g. DS/CS confirm.
        /// </summary>
        /// <param name="context"><see cref="OperationContextTyped"/>.</param>
        /// <returns><see cref="VoidResponseDTO"/>.</returns>
        [HttpPut]
        [Route("[action]")]
        [AuthorizeRoles(Roles.PortalAdministrator)]
        public async Task<IActionResult> UpdateContract([FromBody] OperationContextTyped<UpdateContractRequestDTO> context)
        {
            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(
            async () =>
            {
                var model = context.GetModel();

                this.logger.LogInformation($"Update Contract: {model.OrderId}");

                await this.bookingService.UpdateContract(model);

                return new VoidResponseDTO();
            },
            null,
            null);
        }

        [HttpPost("process/[action]")]
        [AuthorizeRoles(Roles.E3User, Roles.PortalAdministrator, Roles.Positions.Vb, Roles.Positions.Vl, Roles.Positions.Bo, Roles.Positions.Hl)]
        public async Task<IActionResult> Filter(ProcessFilterCriteria model)
        {
            return await EasyWrapper<LinqFilterResponse>.RunAutoAsync<LinqFilterResponse, object>(
                async () =>
                {
                    return await this.bookingService.LinqFilter(model);
                },
                null, null);
        }

        [HttpPost("[action]")]
        [AuthorizeRoles(Roles.PortalAdministrator)]
        public async Task<IActionResult> Archive(OperationContextTyped<ProcessDTO> context)
        {
            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(
                async () =>
                {
                    var archive = await this.bookingService.Archive(context.GetModel());

                    var client = this.bus.CreateRequestClient<IBlobFileUploadRequest>();

                    using var request = client.Create(new
                    {
                        ContainerName = BlobContainerNames.Archive,
                        BlobName = $"{BlobContainerNames.ArchiveContracts}/{archive.FileName}",
                        Data = archive.Data,
                        ContentType = Constants.HttpContentType.ApplicationZip,
                    });

                    var response = await request.GetResponse<IBlobFileUploadResponse<string>>();

                    return new VoidResponseDTO();
                },
                null, null);
        }

        [HttpPatch("[action]")]
        public async Task<IActionResult> SetEposId(OperationContextTyped<SetEposIdRequest> context)
        {
            return await EasyWrapper<VoidResponseDTO>.RunAutoAsync<VoidResponseDTO, object>(
                async () =>
                {
                    var model = context.GetModel();

                    await this.bookingService.SetEposId(model.OrderId, model.EposId);

                    return new VoidResponseDTO();
                },
                null, null);
        }
    }
}
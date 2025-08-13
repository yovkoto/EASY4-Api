namespace Light.Easy.Ds.Api.Controllers
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Log;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Attributes;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Domain.Web.Mvc;
    using Light.Easy.Ds.BusinessLogic;
    using Light.Easy.Ds.BusinessLogic.Abstractions;
    using Light.Easy.Ds.Domain.Constants;
    using Light.Easy.Ds.Domain.Dtos;
    using Light.Easy.Ds.Domain.Messages;
    using Light.Easy.Ds.Domain.Model;
    using Light.Easy.Ds.Domain.Settings;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json;
    using static Light.Easy.Core.Storage.Azure.Domain.Constants;
    using static Light.Easy.Domain.Common.Constants;

    [Route("[controller]")]
    [Authorize(Policy = Policies.Authenticated)]
    public class SignerController : EasyBaseController
    {
        private readonly DsSettings settings;
        private readonly IBus bus;
        private readonly ILogger<SignerController> logger;
        private readonly ISignerService signerService;

        public SignerController(
            IOptions<DsSettings> settings,
            IBus bus,
            ILogger<SignerController> logger,
            ISignerService signerService)
        {
            this.settings = settings.Value;
            this.bus = bus;
            this.logger = logger;
            this.signerService = signerService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Initiate(SignStartRequest model) =>
            await EasyWrapper<BaseWrapperResponse>.RunAutoAsync<BaseWrapperResponse, OperationContext>(
                async () =>
                {
                    this.logger.Information($"Signer Initiate called: {model.OrderId}", SignerService.GetLogContext(model.OrderId));

                    await this.signerService.CancelPrevious(Guid.Parse(model.OrderId));

                    model.FileCollection = JsonConvert.SerializeObject(model.Files);

                    var client = this.bus.CreateRequestClient<SignStartRequestMessage>();

                    using var req = client.Create(
                        new
                        {
                            model.OrderId,
                            model.Email,
                            model.Gender,
                            model.Firstname,
                            model.Surname,
                            model.Username,
                            model.FileCollection,
                            model.Callback,
                            model.Consent,
                            model.Brand,
                            model.CreditDebitType,
                            model.BusinessCase,
                            model.CustomerBirthday,
                            model.NoIdScanRequired,
                            model.ShouldPerformSecurityCheck,
                            model.Msisdn,
                            model.UniqueContractId,
                            model.CustomerType,
                            DsSettings = this.settings,
                        }, timeout: RequestTimeout.None);

                    var response = await req.GetResponse<SignStartResponse>();

                    if (response.Message.Error != null)
                    {
                        return BaseWrapperResponse.BadRequest(response.Message);
                    }

                    return BaseWrapperResponse.Ok(response.Message);
                },
                new OperationContext() { Principal = EasyPrincipal.FromContext(this.HttpContext) },
                null);

        [AllowAnonymous]
        [Security(SecurityRuleIp.Rules.Light, ESecurityType.valdiateIp)]
        [HttpGet("[action]")]
        public async Task<IActionResult> CheckState(string orderId)
        {
            var client = this.bus.CreateRequestClient<Messaging.Sagas.ICheckState>();

            using (var req = client.Create(new { OrderId = orderId }, timeout: RequestTimeout.None))
            {
                var response = await req.GetResponse<Messaging.Sagas.StatusCheckResponse>();

                if (response.Message.State == -1)
                {
                    return this.NotFound();
                }

                return this.Ok(response.Message);
            }
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> Download(string orderId)
        {
            var client = this.bus.CreateRequestClient<IDownloadSignedPdfRequest>();

            using (var req = client.Create(new { OrderId = orderId }, timeout: RequestTimeout.None))
            {
                var response = await req.GetResponse<IDownloadSignedPdfResponse>();

                return this.File(await response.Message.Data.Value, response.Message.ContentType, response.Message.Name);
            }
        }

        /// <summary>
        /// This method was created to ensure a possibility to download the idnow binaries again.
        /// </summary>
        /// <param name="orderId">Id of order.</param>
        /// <param name="idnowOrderId">The eremote id.</param>
        /// <param name="clear">If set the previous downloads will be removed.</param>
        /// <returns><see cref="BaseWrapperResponse"/>.</returns>
        [HttpGet("[action]/{orderId}/{idnowOrderId}")]
        [AuthorizeRoles(Roles.PortalAdministrator)]
        public async Task<IActionResult> ReDownload(Guid orderId, string idnowOrderId, [FromQuery] bool clear) =>
            await EasyWrapper<BaseWrapperResponse>.RunAutoAsync<BaseWrapperResponse, OperationContext>(
                async () =>
                {
                    if (clear)
                    {
                        NetHelper.Run(new NetRequest()
                        {
                            Url = NetPath.Combine(ContainerContext.Current.Configuration.Global.Containers.Where(x => x.Key == Containers.Storage).First().Url, "document/remove"),
                            Data = new BlobFileUploadRequest()
                            {
                                ContainerName = BlobContainerNames.IdNow,
                                BlobName = orderId.ToString() + "*"
                            }
                        });
                    }

                    return BaseWrapperResponse.Ok(await this.signerService.TriggerDownload(orderId, idnowOrderId));
                },
                new OperationContext() { Principal = EasyPrincipal.FromContext(this.HttpContext) },
                null);

        /// <summary>
        /// Will be called after a document was successfully signed on the remote side.
        /// </summary>
        /// <param name="orderId">Remote orderid.</param>
        /// <param name="ref">Easy orderid.</param>
        /// <returns>200 on success.</returns>
        [AllowAnonymous]
        [Security(SecurityRuleIp.Rules.Light, ESecurityType.valdiateIp)]
        [HttpGet("[action]")]
        public async Task<IActionResult> OnFinal(string orderId, string @ref) =>
            await EasyWrapper<BaseWrapperResponse>.RunAutoAsync<BaseWrapperResponse, OperationContext>(
                async () =>
                {
                    this.logger.Information($"Signer OnFinal: {orderId} {@ref}", SignerService.GetLogContext(@ref));

                    var a = await this.signerService.LoadArchive(orderId);

                    if (a == null)
                    {
                        return BaseWrapperResponse.NotFound(ApiError.CreateInstance(ErrorCodes.Container.Ds.OnFinalOrderNotFound, $"Order not found {@ref}"));
                    }

                    // only if it's the active order
                    if (a.IsActive == true)
                    {
                        await this.bus.Publish<ISignCallbackMessage>(new { Ref = @ref });
                    }
                    else
                    {
                        // the callback is for an order which is no more active => remove all on the remote side.
                        await this.signerService.DeleteIdent(new CleanupModel()
                        {
                            OrderId = a.OrderId,
                            RemoteOrderId = a.RemoteOrderId
                        });
                    }

                    return BaseWrapperResponse.Ok(new { OrderId = @ref });
                },
                new OperationContext() { Principal = EasyPrincipal.FromContext(this.HttpContext) },
                null);

        [HttpGet]
        [Route("~/[controller]/fetch/{id}")]
        public async Task<IActionResult> Fetch(Guid id) =>
            await EasyWrapper<BaseWrapperResponse>.RunAutoAsync<BaseWrapperResponse, OperationContext>(
                async () =>
                {
                    this.logger.Information($"Signer OnFinal: {id}", SignerService.GetLogContext(id.ToString()));

                    return BaseWrapperResponse.Ok(await this.signerService.Fetch(id));
                },
                new OperationContext() { Principal = EasyPrincipal.FromContext(this.HttpContext) },
                null);

        /// <summary>
        /// This method will only deliver the model for the confirmation.
        /// </summary>
        /// <param name="id">The id of the order being tested.</param>
        /// <returns>Damo data for test.</returns>
        [HttpGet]
        [Route("~/[controller]/archive/{id}")]
        public async Task<IActionResult> Archive(string id) =>
            await EasyWrapper<BaseWrapperResponse>.RunAutoAsync<BaseWrapperResponse, OperationContext>(
                async () =>
                {
                    this.logger.Information($"Get archive", SignerService.GetLogContext(id));

                    return BaseWrapperResponse.Ok(await this.signerService.PrepareArchive(id));
                },
                new OperationContext() { Principal = EasyPrincipal.FromContext(this.HttpContext) },
                null);

        /// <summary>
        /// Same as <see cref="Archive"/> but wil ldeliver only success and order id.
        /// </summary>
        /// <param name="id">The id of the order being tested.</param>
        /// <returns>Damo data for test.</returns>
        [HttpGet]
        [Route("~/[controller]/archive/{id}/silent")]
        public async Task<IActionResult> ArchiveSilent(string id) =>
            await EasyWrapper<BaseWrapperResponse>.RunAutoAsync<BaseWrapperResponse, OperationContext>(
                async () =>
                {
                    var a = await this.signerService.PrepareArchive(id);

                    return BaseWrapperResponse.Ok(new { Creator = a.BranchId, SessionId = a.SessionId });
                },
                new OperationContext() { Principal = EasyPrincipal.FromContext(this.HttpContext) },
                null);

        /// <summary>
        /// This method will execute the confirmation on the remote system.
        /// </summary>
        /// <param name="id">The id of the order being confirmed.</param>
        /// <param name="backup">The strategy which will be used.</param>
        /// <returns>The header file complete.</returns>
        [HttpPut]
        [AuthorizeRoles(Roles.PortalAdministrator)]
        [EnvironmentRestriction(Constants.Environments.Production)]
        [Route("~/[controller]/confirm/{id}/{backup}")]
        public async Task<IActionResult> Confirm(Guid id, EDsBackups backup) =>
            await EasyWrapper<BaseWrapperResponse>.RunAutoAsync<BaseWrapperResponse, OperationContext>(
                async () =>
                {
                    var a = await this.signerService.Archive(this.CreateModel(id, backup));

                    return BaseWrapperResponse.Ok(a);
                },
                new OperationContext() { Principal = EasyPrincipal.FromContext(this.HttpContext) },
                null);

        /// <summary>
        /// This method will exeute the confirmation on the remote system.
        /// </summary>
        /// <param name="id">The id of the order being confirmed.</param>
        /// <param name="backup">The strategy which will be used.</param>
        /// <returns>The header file complete.</returns>
        [HttpPut]
        [EnvironmentRestriction(Constants.Environments.Production)]
        [AuthorizeRoles(Roles.PortalAdministrator)]
        [Route("~/[controller]/confirm/{id}/silent/{backup}")]
        public async Task<IActionResult> ConfirmSilent(Guid id, EDsBackups backup) =>
            await EasyWrapper<BaseWrapperResponse>.RunAutoAsync<BaseWrapperResponse, OperationContext>(
                async () =>
                {
                    var a = await this.signerService.Archive(this.CreateModel(id, backup));

                    return BaseWrapperResponse.Ok(new { OrderId = id, Creator = a.Creator, SessionId = a.ArchiveSessionId });
                },
                new OperationContext() { Principal = EasyPrincipal.FromContext(this.HttpContext) },
                null);

        /// <summary>
        /// We will call ths method from e3.backend and frontend to log some info about the process.
        /// </summary>
        /// <param name="model"><see cref="VerifyModel"/>.</param>
        /// <returns><see cref="BaseWrapperResponse"/>.</returns>
        [HttpPut]
        [Route("~/[controller]/verify/{id}")]
        public async Task<IActionResult> Verify(VerifyModel model) =>
            await EasyWrapper<BaseWrapperResponse>.RunAutoAsync<BaseWrapperResponse, OperationContext>(
                async () =>
                {
                    var a = await this.signerService.Verify(model);

                    return BaseWrapperResponse.Ok(a);
                },
                new OperationContext() { Principal = EasyPrincipal.FromContext(this.HttpContext) },
                null);

        /// <summary>
        /// Will trigger an cacnel api call on the remote side.
        /// </summary>
        /// <param name="model"><see cref="CleanupModel"/>.</param>
        /// <param name="id">Id of the order being canceled.</param>
        /// <returns><see cref="BaseWrapperResponse"/>.</returns>
        [HttpPut]
        [Route("~/[controller]/cancel/{id}")]
        public async Task<IActionResult> Cancel(CleanupModel model) =>
            await EasyWrapper<BaseWrapperResponse>.RunAutoAsync<BaseWrapperResponse, OperationContext>(
                async () =>
                {
                    var a = await this.signerService.CancelOrder(model);

                    return BaseWrapperResponse.Ok(a);
                },
                new OperationContext() { Principal = EasyPrincipal.FromContext(this.HttpContext) },
                null);

        [HttpGet]
        [Route("~/[controller]/[action]/{id}")]
        public async Task<IActionResult> Test(string id)
        {
            return this.Ok(await this.signerService.Process("manual", id));
        }

        private ArchiveModel CreateModel(Guid id, EDsBackups config)
        {
            return new ArchiveModel() { OrderId = id, Backup = config, Username = EasyPrincipal.FromContext(this.HttpContext).Username };
        }
    }
}

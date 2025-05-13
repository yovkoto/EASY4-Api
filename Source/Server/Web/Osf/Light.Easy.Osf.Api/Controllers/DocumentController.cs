namespace Light.Easy.Osf.Api.Controllers
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;
    using AutoMapper;
    using Light.Easy.ContractSummary.Domain;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Attributes;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Osf.BusinessLogic;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.BusinessLogic.Models;
    using Light.Easy.Osf.DataAccess.Abstractions;
    using Light.Easy.Osf.Domain.ContractSummaryModels;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using static Light.Easy.Core.Storage.Azure.Domain.Constants;
    using static Light.Easy.Domain.Common.Constants;

    public class DocumentController : ApiController
    {
        private readonly ILigService ligService;
        private readonly IContractSummaryService contractSummaryService;
        private readonly IContractSummaryRepository contractSummaryRepository;
        private readonly ICache cache;
        private readonly IMapper mapper;
        private readonly IBus bus;
        private readonly ILogger<DocumentController> logger;

        public DocumentController(ILigService ligService, IContractSummaryService contractSummaryService,
            IContractSummaryRepository contractSummaryRepository, ICache cache,
            IMapper mapper,
            IBus bus,
            ILogger<DocumentController> logger)
        {
            this.ligService = ligService;
            this.contractSummaryService = contractSummaryService;
            this.contractSummaryRepository = contractSummaryRepository;
            this.cache = cache;
            this.mapper = mapper;
            this.bus = bus;
            this.logger = logger;
        }

        [HttpGet("[action]/{processId}")]
        public async Task<ActionResult<Document>> Check(Guid processId)
        {
            Document requestToLig = await this.ligService.GetCallbackDocuByProcessId(processId);
            return requestToLig;
        }

        [HttpGet("{id}/download")]
        public async Task<IActionResult> Download(string id)
        {
            var client = this.bus.CreateRequestClient<IBlobSearchRequest>();

            using var request = client.Create(new
            {
                ContainerName = BlobContainerNames.CallbackDocuments,
                BlobName = id
            });

            var response = await request.GetResponse<IBlobList>();

            if (response.Message.Data.Count() > 0)
            {
                var clientDld = this.bus.CreateRequestClient<IBlobFileDownloadRequest>();

                using var requestDld = client.Create(new
                {
                    ContainerName = BlobContainerNames.CallbackDocuments,
                    BlobName = response.Message.Data.First().Name
                });

                var responseDld = await request.GetResponse<IBlobFileDownloadResponse>();

                var mem = new MemoryStream(await responseDld.Message.Data.Value);

                return new FileStreamResult(mem, responseDld.Message.ContentType);
            }

            return this.NotFound();
        }

        [HttpPost("[action]")]
        [Security(SecurityRuleIp.Rules.Light, ESecurityType.valdiateIp)]
        [EnvironmentRestriction(Constants.Environments.Production)]
        public async Task<ActionResult<ConfirmSummaryResponseModel>> Confirm(OperationContextTyped<ConfirmSummaryRequestModel> req)
        {
            return this.Ok(this.mapper.Map<ConfirmSummaryResponseModel>(await this.contractSummaryService.Confirm(req)));
        }

        [HttpPost("[action]")]
        [AuthorizeRoles(Roles = Roles.E3User)]
        public async Task<IActionResult> Process(OperationContextTyped<CsProcess> context, Guid processId)
        {
            var res = await this.contractSummaryService.Prepare(context.Unwrap(this.HttpContext)) as ContractSummaryModel;

            LigDataModel output;

            if (res.cs.MobilePostPaid != null && res.cs.FixedNet == null && res.cs.Cable == null)
            {
                output = await this.ligService.SendDocumentMobile(res.cs, context);
            }
            else if (res.cs.FixedNet != null && res.cs.MobilePostPaid == null && res.cs.Cable == null)
            {
                output = await this.ligService.SendDocumentFixed(res.cs, context);
            }
            else if (res.cs.Cable != null && res.cs.MobilePostPaid == null && res.cs.FixedNet == null)
            {
                output = await this.ligService.SendDocumentCable(res.cs, context);
            }
            else
            {
                output = await this.ligService.SendDocumentMulti(res.cs, context);
            }

            res.Lig = output;

            var response = new ConfirmSummaryResponseModel()
            {
                ContractSummaryId = res.Lig.ContractId,
                ProcessId = context.GetModel().Id
            };

            this.logger.LogInformation("processed CS: " + JsonConvert.SerializeObject(response));

            return this.Ok(response);
        }
    }
}
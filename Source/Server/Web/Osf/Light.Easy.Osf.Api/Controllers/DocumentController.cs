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
        public async Task<ActionResult<ConfirmSummaryResponseModel>> Confirm(OperationContextTyped<ConfirmSummaryRequestModel> req)
        {
            var csEntity = await this.contractSummaryRepository.GetByKey(req.GetModel().ContractSummaryId)
                ?? throw new Easy.Domain.Shared.Error.EasyException(ErrorCodes.Container.Osf.OsfContractSummaryNotFoundInDb);

            // ContractSummaryCache csCache = mapper.Map<ContractSummaryCache>(csEntity);

            // csCache = this.mapper.Map(context.model, csCache);
            ContractSummaryModel res = JsonConvert.DeserializeObject<ContractSummaryRequestModel>(csEntity.Request).ToContractSummaryModel();

            res.communicationConfiguration.archiv = true; // confirm the CS request we send earlyear
            res.communicationConfiguration.kommunikationDurchfuehren = false;

            Domain.DocumentModels.cs cs = res.cs;

            ConfirmSummaryRequestModel model = req.GetModel();
            foreach (var order in model.Orders)
            {
                if (order.BrandId == BrandKeys.Vodafone)
                {
                    cs.MobilePostPaid.OrderNumber = order.OrderNumber;
                }
                else if (order.BrandId == BrandKeys.Cable)
                {
                    cs.Cable[0].OrderNumber = order.OrderNumber;
                }
                else if (order.BrandId == BrandKeys.Dsl)
                {
                    cs.FixedNet.OrderNumber = order.OrderNumber;
                }
            }

            if (model.Orders.Count > 1 && res.communicationOrder.MasterData.DispatchInfo.Receiver.MultiKundennummern != null && res.communicationOrder.MasterData.DispatchInfo.Receiver.MultiKundennummern.Kundennummer != null)
            {
                var indexOrder = model.Orders.FindIndex(x => x.BrandId == BrandKeys.Vodafone);
                var indexMultiVF = res.communicationOrder.MasterData.DispatchInfo.Receiver.MultiKundennummern.Kundennummer
                    .Select((obj, index) => new { Object = obj, Index = index })
                    .FirstOrDefault(x => x.Object.art == EContractSummaryCustomerType.BAN.ToString());

                if (indexOrder != -1 && indexMultiVF != null)
                {
                    res.communicationOrder.MasterData.DispatchInfo.Receiver.MultiKundennummern.Kundennummer[indexMultiVF.Index].Value = model.Orders[indexOrder].OrderNumber;
                }
            }
            else // (model.Orders.Count == 1) kp fix: https://lightds.atlassian.net/browse/EO-2818
            {
                EActivationType activationType;
                var compare = Enum.TryParse(model.Orders[0].activationType, out activationType);
                if (model.Orders[0].BrandId == BrandKeys.Vodafone && compare)
                {
                    if (activationType == EActivationType.actDefault || activationType == EActivationType.portDefault || activationType == EActivationType.creditDebitChange)
                    {
                        res.communicationOrder.MasterData.DispatchInfo.Receiver.Kundennummer = model.Orders[0].OrderNumber;
                    }
                }
            }

            /*
             * 2023-04-03 sm -> we confirm only the orders that are part of the request, e.g. DSL customer books VF and in entity are both stored
             */
            var process = JsonConvert.DeserializeObject<OperationContextTyped<CsProcess>>(csEntity.Context);
            process.GetModel().Orders = process.GetModel().Orders
                .Where(x => model.Orders.Select(y => y.OrderId).ToList()
                .Contains(x.Id))
                .ToList();

            var ligResp = await (this.ligService as LigService).SendRequestToLig(
                res.communicationConfiguration,
                res.communicationOrder,
                res.cs,
                process,
                model);

            csEntity.ArchivedContractSummaryId = ligResp.ContractId;

            return this.Ok(this.mapper.Map<ConfirmSummaryResponseModel>(csEntity));
        }

        [HttpPost("[action]")]
        [AuthorizeRoles(Roles = Roles.E3User)]
        public async Task<IActionResult> Process(OperationContextTyped<CsProcess> context, Guid processId)
        {
            return Ok(new { ok = 1 });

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
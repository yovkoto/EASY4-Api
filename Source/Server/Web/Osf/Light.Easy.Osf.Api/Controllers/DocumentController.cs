namespace Light.Easy.Osf.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.BusinessLogic.Models;
    using Microsoft.AspNetCore.Mvc;
    using Light.Easy.Osf.Domain.ContractSummaryModels;
    using Light.Easy.Osf.BusinessLogic;
    using Light.Easy.Domain.Abstractions;
    using AutoMapper;
    using System;
    using System.Xml;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Osf.DataAccess.Abstractions;
    using Light.Easy.ContractSummary.Domain;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    public class DocumentController : ApiController
    {
        private readonly ILigService ligService;
        private readonly IContractSummaryService contractSummaryService;
        private readonly IContractSummaryRepository contractSummaryRepository;
        private readonly ICache cache;
        private readonly IMapper mapper;

        public DocumentController(ILigService ligService, IContractSummaryService contractSummaryService, IContractSummaryRepository contractSummaryRepository, ICache cache, IMapper mapper)
        {
            this.ligService = ligService;
            this.contractSummaryService = contractSummaryService;
            this.contractSummaryRepository = contractSummaryRepository;
            this.cache = cache;
            this.mapper = mapper;
        }

        [HttpGet("[action]/{processId}")]
        public async Task<ActionResult<Document>> Check(Guid processId)
        {
            Document requestToLig = await this.ligService.GetCallbackDocuByProcessId(processId);
            return requestToLig;
        }

        [HttpPost("[action]")]
        public async Task<ActionResult<ConfirmSummaryResponseModel>> Confirm(OperationContextTyped<ConfirmSummaryRequestModel> req)
        {
            var csEntity = await contractSummaryRepository.GetByKey(req.model.ContractSummaryId);

            if (csEntity == null)
            {
                throw new Easy.Domain.Shared.Error.EasyException(Easy.Domain.Common.Constants.ErrorCodes.Container.Osf.OsfContractSummaryNotFoundInDb);
            }

            //ContractSummaryCache csCache = mapper.Map<ContractSummaryCache>(csEntity);

            //csCache = this.mapper.Map(context.model, csCache);
            ContractSummaryModel res = JsonConvert.DeserializeObject<ContractSummaryRequestModel>(csEntity.Request).ToContractSummaryModel();

            res.communicationConfiguration.archiv = true; // confirm the CS request we send earlyear
            res.communicationConfiguration.kommunikationDurchfuehren = false; // TODO WE SET THIS CAUSE WE DONT WANT CALLBACK IN COFIRMATION (ARHIVATION) BUT NOT WORKING

            Domain.DocumentModels.cs cs = res.cs;

            ConfirmSummaryRequestModel model = req.model;
            foreach (var order in model.Orders)
            {
                if (order.BrandId == BrandKeys.Vodafone)
                {
                    cs.MobilePostPaid.OrderNumber = order.OrderNumber;
                }
                else if (order.BrandId == BrandKeys.Cable)
                {
                    // TODO: SUPPORT MULTIPLE CABLE ORDERS HERE NOT ONLY FIRST
                    cs.Cable[0].OrderNumber = order.OrderNumber;
                }
                else if (order.BrandId == BrandKeys.Dsl)
                {
                    cs.FixedNet.OrderNumber = order.OrderNumber;
                }
            }
            //var context = JsonConvert.DeserializeObject<ContractSummaryModel>(csEntity.Request);
            var ligResp = await (this.ligService as LigService).SendRequestToLig(res.communicationConfiguration,
                res.communicationOrder,
                res.cs,
                JsonConvert.DeserializeObject<OperationContextTyped<CsProcess>>(csEntity.Context),
                model);

            // Save the new (ArchivedID) to cache
            csEntity.ArchivedContractSummaryId = ligResp.ContractId;
            csEntity.ArhivedDate = DateTime.Now;

            // Transfer Cache to Db to save the ArchivedContractSummaryId
            await ((LigService)this.ligService).CsCacheSave(csEntity);

            //await this.cache.RemoveAsync(csCache.Key);

            return Ok(this.mapper.Map<ConfirmSummaryResponseModel>(csEntity));
        }

        /*
        [HttpPost("[action]")]
        public async Task<IActionResult> Process(OperationContextTyped<ProcessDTO> context, Guid processId)
        {
            var res = (await this.contractSummaryService.Prepare(context.Unwrap(HttpContext)) as ContractSummaryModel);

            LigDataModel output;

            if (res.cs.MobilePostPaid != null && res.cs.FixedNet == null && res.cs.Cable == null) //mobile only
            {
                //in vvl casea  attach the customer

                if (context.model.Orders[0].ActivationType == Easy.Domain.Common.Enums.EActivationType.bookService)
                {
                    context.model.Orders[0].Customer = context.model.Customer;
                }
                else if (context.model.eEasy3LogicalBusinessCasesForCS == Easy.Domain.Common.Enums.EEasy3LogicalBusinessCasesForCS.contractExtensionWithCurrentTariff || context.model.eEasy3LogicalBusinessCasesForCS == Easy.Domain.Common.Enums.EEasy3LogicalBusinessCasesForCS.contractExtensionWithNewTariff)
                {
                    context.model.Orders[0].Customer = context.model.Customer;
                }

                output = await this.ligService.SendDocumentMobile(res.cs, context);
            }
            else if (res.cs.FixedNet != null && res.cs.MobilePostPaid == null && res.cs.Cable == null) // dsl only
            {
                output = await this.ligService.SendDocumentFixed(res.cs, context);
            }
            else if (res.cs.Cable != null && res.cs.MobilePostPaid == null && res.cs.FixedNet == null) //kabel only
            {
                output = await this.ligService.SendDocumentCable(res.cs, context);
            }
            else // mix of them
            {
                output = await this.ligService.SendDocumentMulti(res.cs, context);
            }

            res.Lig = output;

            var response = new ConfirmSummaryResponseModel()
            {
                ContractSummaryId = res.Lig.ContractId,
                ProcessId = context.GetModel().Id
            };

            return Ok(response);
        }
        */

        [HttpPost("[action]")]
        public async Task<IActionResult> Process(OperationContextTyped<CsProcess> context, Guid processId)
        {
            var res = (await this.contractSummaryService.Prepare(context.Unwrap(HttpContext)) as ContractSummaryModel);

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

            return Ok(response);
        }
    }
}
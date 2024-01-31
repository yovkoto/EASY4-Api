namespace Light.Easy.Storage.Web.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Light.Easy.Core.Storage.Azure.Domain;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Domain.Shared.Utils;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

    public class DocumentController : ApiController
    {
        private const string OteloGlobalBlobFileName = "otelo-global.json";

        private readonly IDocumentRepository documentRepository;
        private readonly ILogger<DocumentController> logger;
        private readonly IStorageService storageService;

        public DocumentController(
            IDocumentRepository documentRepository,
            IStorageService storageSerevice,
            ILogger<DocumentController> logger)
        {
            this.documentRepository = documentRepository;
            this.storageService = storageSerevice;
            this.logger = logger;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Index(string id)
        {
            return await EasyWrapper<DocumentActionResultDTO>.RunAutoAsync<DocumentActionResultDTO, OperationContext>(
                async () =>
            {
                this.logger.LogInformation($"document: {id}");

                var principal = EasyPrincipal.FromContext(this.HttpContext);

                var doc = await this.documentRepository.GetByName(id);

                var result = await this.storageService.GetByName(id, Core.Storage.Azure.Domain.Constants.BlobContainerNames.Contracts);

                DocumentActionResultDTO res = new DocumentActionResultDTO()
                {
                    ContentType = result.ContentType,
                    Name = id,
                    Binary = result.Data
                };

                return res;
            },
                null,
                null);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Upload(IBlobFileUploadRequest model)
        {
            this.logger.LogInformation($"Try to upload {model.BlobName}/{model.Data.ToString().Length} -> {model.ContainerName} ");

            await this.storageService.Save(model.BlobName, model.ContainerName, await model.Data.Value, model.ContentType, model.Tags);

            return Ok(new { Id = model.BlobName });
        }

        [HttpGet("otelo/global")]
        public async Task<IActionResult> GetStaticOteloGlobal()
        {
            return await EasyWrapper<BaseBlobResponse>.RunAutoAsync<BaseBlobResponse, OperationContext>(
                async () =>
                {
                    return await this.storageService.GetByName(OteloGlobalBlobFileName, Core.Storage.Azure.Domain.Constants.BlobContainerNames.OteloGlobal);
                },
                null,
                null);
        }
    }
}
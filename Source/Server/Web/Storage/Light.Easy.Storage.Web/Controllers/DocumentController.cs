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

    public class DocumentController(
        IDocumentRepository documentRepository,
        IStorageService storageService,
        IStorageServiceFactory storageServiceFactory,
        ILogger<DocumentController> logger)
        : ApiController
    {
        private const string OteloGlobalBlobFileName = "otelo-global.json";

        [HttpGet("{id}")]
        public async Task<IActionResult> Index(string id)
        {
            return await EasyWrapper<DocumentActionResultDTO>.RunAutoAsync<DocumentActionResultDTO, OperationContext>(
                async () =>
            {
                logger.LogInformation($"document: {id}");

                var principal = EasyPrincipal.FromContext(this.HttpContext);

                var doc = await documentRepository.GetByName(id);

                var result = await storageService.GetByName(id, Core.Storage.Azure.Domain.Constants.BlobContainerNames.Contracts);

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
            logger.LogInformation($"Try to upload {model.BlobName}/{model.Data.ToString().Length} -> {model.ContainerName} ");

            var service = await storageServiceFactory.GetStorageService(model);

            await service.Save(model.BlobName, model.ContainerName, await model.Data.Value, model.ContentType, model.Tags);

            return this.Ok(new { Id = model.BlobName });
        }

        [HttpDelete("[action]")]
        public async Task<IActionResult> Remove(BlobFileUploadRequest model)
        {
            logger.LogInformation($"Try to remove {model.Name} ");

            var service = await storageServiceFactory.GetStorageService(model);

            await service.Remove(model.BlobName, model.ContainerName, model.Name);

            return this.Ok(new { Id = model.BlobName });
        }

        [HttpGet("otelo/global")]
        public async Task<IActionResult> GetStaticOteloGlobal() => await EasyWrapper<BaseBlobResponse>.RunAutoAsync<BaseBlobResponse, OperationContext>(
                async () =>
                {
                    return await storageService.GetByName(OteloGlobalBlobFileName, Constants.BlobContainerNames.OteloGlobal);
                },
                null,
                null);
    }
}
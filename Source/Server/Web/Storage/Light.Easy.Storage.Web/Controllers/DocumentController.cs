namespace Light.Easy.Storage.Web.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Domain.Shared.Utils;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

    public class DocumentController : ApiController
    {
        private readonly IDocumentRepository documentRepository;
        private readonly ILogger<DocumentController> logger;
        private readonly IStorageService storageService;

        public DocumentController(IDocumentRepository documentRepository,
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
            return await EasyWrapper<DocumentActionResultDTO>.RunAutoAsync<DocumentActionResultDTO, OperationContext>(async () =>
            {
                this.logger.LogInformation($"document: {id}");

                var principal = EasyPrincipal.FromContext(HttpContext);

                var doc = await this.documentRepository.GetByName(id);

                var result = await this.storageService.GetByName(id, Constants.BlobContainers.Contracts);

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
    }
}
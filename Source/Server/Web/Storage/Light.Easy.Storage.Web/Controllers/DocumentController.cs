using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Light.Easy.Booking.DataAccess.Abstractions;
using Light.Easy.Core.Storage.Azure.BusinessLogic.Abstractions;
using Light.Easy.Domain.Common;
using Light.Easy.Domain.Data.DTO;
using Light.Easy.Domain.Security;
using Light.Easy.Domain.Shared.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Light.Easy.Domain.Common.Utils;

namespace Light.Easy.Storage.Web.Controllers
{
    [ApiController]
    [Route("{controller}")]
    public class DocumentController : ControllerBase
    {
        private readonly IDocumentRepository documentRepository;
        private readonly ILogger<DocumentController> logger;
        private readonly IStorageService storageSerevice;

        public DocumentController(IDocumentRepository documentRepository,
            IStorageService storageSerevice,
            ILogger<DocumentController> logger) {
            this.documentRepository = documentRepository;
            this.storageSerevice = storageSerevice;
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

                var data = await this.storageSerevice.GetByName(id, Constants.BlobContainers.Contracts);

                DocumentActionResultDTO res = new DocumentActionResultDTO() {
                    contentType = doc.contentType,
                    name = doc.name,
                    binary = data.ToByteArray()
                };

                return res;
                //return ((OteloBrandService)this.brandService).Login(context.Unwrap()).GetAwaiter().GetResult();
            },
            null,
            null);
        }
    }
}
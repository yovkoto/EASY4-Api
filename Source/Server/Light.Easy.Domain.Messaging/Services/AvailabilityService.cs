namespace Light.Easy.Domain.Messaging.Services
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Core.Storage.Azure.Domain;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Messaging.Models;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using MassTransit;
    using static Light.Easy.Domain.Common.Constants;

    public class AvailabilityService : IAvailabilityService
    {
        private readonly IBus bus;
        private readonly IMongoService mongoService;

        public AvailabilityService(IBus bus, IMongoService mongoService)
        {
            this.bus = bus;
            this.mongoService = mongoService;
        }

        public async Task<Guid> Add(AvailabilityModel model)
        {
            var contentType = model.Avl.Id switch
            {
                BrandKeys.Cable => HttpContentType.ApplicationJson,
                BrandKeys.Cable2 => HttpContentType.ApplicationJson,
                BrandKeys.Dsl => HttpContentType.ApplicationXML,
                BrandKeys.Tivano => HttpContentType.ApplicationJson,
                _ => HttpContentType.ApplicationJson,
            };

            var id = Guid.NewGuid();
            var client = this.bus.CreateRequestClient<IBlobFileUploadRequest>();
            using var request = client.Create(new
            {
                ContainerName = Constants.BlobContainerNames.TempAvl,
                BlobName = $"{id}-{model.Avl.Id}",
                ContentType = contentType,
                Data = System.Text.Encoding.UTF8.GetBytes(model.Raw),
                Tags = new Dictionary<string, string>()
                {
                        { Constants.BlobTags.Name, Constants.BlobContainerNames.TempAvl },
                        { Constants.BlobTags.Date, DateTime.Now.ToString(Common.Defaults.DefaultDateTimeFormatIso) }
                }
            });

            var mongoEntity = new MongoBase
            {
                Id = id.ToString(),
                Timestamp = DateTime.Now,
                Data = new
                {
                    AddressId = model.Avl,
                },
            };

            await this.mongoService.AddAsync(mongoEntity);

            var response = await request.GetResponse<IBlobFileUploadResponse<string>>();

            return id;
        }

        public async Task<Guid> Update(AvailabilityModel model)
        {
            if (model.Avl.Id != BrandKeys.Cable && model.Avl.Id != BrandKeys.Cable2)
            {
                throw new EasyException(ErrorCodes.Brand.ActionNotAllowedForBrand);
            }

            var client = this.bus.CreateRequestClient<IBlobFileUploadRequest>();
            using var request = client.Create(new
            {
                ContainerName = Constants.BlobContainerNames.TempAvl,
                BlobName = $"{model.Id}-{model.Avl.Id}",
                ContentType = HttpContentType.ApplicationJson,
                Data = System.Text.Encoding.UTF8.GetBytes(model.Raw),
                Tags = new Dictionary<string, string>()
                {
                        { Constants.BlobTags.Name, Constants.BlobContainerNames.TempAvl },
                        { Constants.BlobTags.Date, DateTime.Now.ToString(Common.Defaults.DefaultDateTimeFormatIso) }
                }
            });

            var response = await request.GetResponse<IBlobFileUploadResponse<string>>();

            var mongoEntity = new MongoBase
            {
                Id = model.Id.ToString(),
                Timestamp = DateTime.Now,
                Data = new
                {
                    AddressId = model.Avl,
                },
            };

            await this.mongoService.UpdateAsync(mongoEntity);

            return model.Id;
        }
    }
}

namespace Light.Easy.Domain.Messaging.Services
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Core.Storage.Azure.Domain;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Messaging.Models;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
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
            var meta = this.GetFileMeta(model.Avl.Id);

            var id = Guid.NewGuid();
            var client = this.bus.CreateRequestClient<IBlobFileUploadRequest>();
            using var request = client.Create(new
            {
                ContainerName = Constants.BlobContainerNames.TempAvl,
                BlobName = $"{id}-{model.Avl.Id}{meta.Extension}",
                ContentType = meta.ContentType,
                Data = System.Text.Encoding.UTF8.GetBytes(model.Raw),
                Tags = new Dictionary<string, string>()
                {
                        { Constants.BlobTags.Name, Constants.BlobContainerNames.TempAvl },
                        { Constants.BlobTags.Date, DateTime.Now.ToString(Common.Defaults.DefaultDateTimeFormatIso) }
                }
            });

            var response = await request.GetResponse<IBlobFileUploadResponse<string>>();

            var mongoEntity = new Availability
            {
                Id = id.ToString(),
                Timestamp = DateTime.Now,
                Data = new
                {
                    AddressId = model.Avl,
                },
            };

            await this.mongoService.AddAsync(mongoEntity);
            return id;
        }

        public async Task<Guid> Update(AvailabilityModel model)
        {
            if (model.Avl.Id != BrandKeys.Cable && model.Avl.Id != BrandKeys.Cable2)
            {
                throw new EasyException(ErrorCodes.Brand.ActionNotAllowedForBrand);
            }

            var meta = this.GetFileMeta(model.Avl.Id);
            var client = this.bus.CreateRequestClient<IBlobFileUploadRequest>();
            using var request = client.Create(new
            {
                ContainerName = Constants.BlobContainerNames.TempAvl,
                BlobName = $"{model.Id}-{model.Avl.Id}{meta.Extension}",
                ContentType = meta.ContentType,
                Data = System.Text.Encoding.UTF8.GetBytes(model.Raw),
                Tags = new Dictionary<string, string>()
                {
                        { Constants.BlobTags.Name, Constants.BlobContainerNames.TempAvl },
                        { Constants.BlobTags.Date, DateTime.Now.ToString(Common.Defaults.DefaultDateTimeFormatIso) }
                }
            });

            var currentEntity = await this.mongoService.FindAsync<Availability>(model.Id.ToString());
            if (currentEntity == null)
            {
                throw new EasyException(ErrorCodes.Mongo.EntityNotFound);
            }

            var response = await request.GetResponse<IBlobFileUploadResponse<string>>();

            var mongoEntity = new Availability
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

        private FileMeta GetFileMeta(string brand)
        {
            var meta = new FileMeta
            {
                ContentType = HttpContentType.ApplicationJson,
                Extension = ".json"
            };

            switch (brand)
            {
                case BrandKeys.Cable:
                    meta.ContentType = HttpContentType.ApplicationJson;
                    meta.Extension = ".json";
                    break;
                case BrandKeys.Cable2:
                    meta.ContentType = HttpContentType.ApplicationJson;
                    meta.Extension = ".json";
                    break;
                case BrandKeys.Dsl:
                    meta.ContentType = HttpContentType.ApplicationXML;
                    meta.Extension = ".xml";
                    break;
                case BrandKeys.Tivano:
                case BrandKeys.Dsl2:
                    meta.ContentType = HttpContentType.ApplicationJson;
                    meta.Extension = ".json";
                    break;
                default:
                    meta.ContentType = HttpContentType.ApplicationJson;
                    meta.Extension = ".json";
                    break;
            }

            return meta;
        }
    }
}

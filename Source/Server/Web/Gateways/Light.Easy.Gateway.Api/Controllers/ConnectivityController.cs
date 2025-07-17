namespace Light.Easy.Gateway.Api.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;
    using Azure.Identity;
    using Azure.Security.KeyVault.Secrets;
    using Light.Easy.Booking.DataAccess;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using MassTransit;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Hosting;

    [ApiController]
    [Route("[controller]")]
    public class ConnectivityController : ControllerBase
    {
        private readonly IConfiguration configuration;
        private readonly IHostEnvironment hostEnvironment;
        private readonly IMongoService mongoService;
        private readonly ICache cache;
        private readonly BookingDbContext db;
        private readonly IBus bus;
        private readonly SecretClient client;

        public ConnectivityController(IConfiguration configuration, IHostEnvironment hostEnvironment, IMongoService mongoService, ICache cache, BookingDbContext db, IBus bus)
        {
            this.configuration = configuration;
            this.hostEnvironment = hostEnvironment;

            this.mongoService = mongoService;
            this.cache = cache;
            this.db = db;
            this.bus = bus;

            if (!ContainerContext.Current.IsStagingEnvironment)
            {
                string keyVaultName = Environment.GetEnvironmentVariable("KEY_VAULT_NAME");
                var kvUri = "https://" + keyVaultName + ".vault.azure.net";
                var client = new SecretClient(new Uri(kvUri), new DefaultAzureCredential());
                this.client = client;
            }
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            if (this.hostEnvironment.IsProduction())
            {
                return this.NotFound();
            }

            StringBuilder errorsSb = new StringBuilder();
            bool mongoCon = false,
                redisCon = false,
                sqlCon = false,
                sbCon = false,
                keyvCon = false,
                blobsCon = false;

            string key = Guid.NewGuid().ToString();

            try
            {
                await this.mongoService.AddAsync(new TestMongoCollection() { Id = key });
                await this.mongoService.DeleteAsync<TestMongoCollection>(key);
                mongoCon = true;
            }
            catch (Exception ex)
            {
                mongoCon = false;
                errorsSb.AppendLine(ex.ToString());
            }

            try
            {
                await this.cache.SetObjectAsync(key, new TestMongoCollection() { Id = key });
                await this.cache.RemoveAsync(key);
                redisCon = true;
            }
            catch (Exception ex)
            {
                redisCon = false;
                errorsSb.AppendLine(ex.ToString());
            }

            try
            {
                await this.db.Database.OpenConnectionAsync();
                await this.db.Database.CloseConnectionAsync();
                sqlCon = true;
            }
            catch (Exception ex)
            {
                sqlCon = false;
                errorsSb.AppendLine(ex.ToString());
            }

            try
            {
                await this.bus.Publish(new TestMongoCollection() { Id = key });
                sbCon = true;
            }
            catch (Exception ex)
            {
                sbCon = false;
                errorsSb.AppendLine(ex.ToString());
            }

            try
            {
                if (!ContainerContext.Current.IsStagingEnvironment)
                {
                    await this.client.SetSecretAsync(new KeyVaultSecret(key, key));
                    await this.client.StartDeleteSecretAsync(key);
                }
                else
                {
                    var kvUri = $"https://{this.configuration.GetValue<string>("KeyVault:Name")}.vault.azure.net/";

                    var defAzureCredOpts = new DefaultAzureCredentialOptions();

                    var client = new SecretClient(new Uri(kvUri), new DefaultAzureCredential(defAzureCredOpts));

                    await client.SetSecretAsync(new KeyVaultSecret(key, key));
                    await client.StartDeleteSecretAsync(key);
                }

                keyvCon = true;
            }
            catch (Exception ex)
            {
                keyvCon = false;
                errorsSb.AppendLine(ex.ToString());
            }

            if (!ContainerContext.Current.IsStagingEnvironment)
            {
                return this.Ok(new { mongoCon, redisCon, sqlCon, sbCon, keyvCon });
            }

            try
            {
                var client = this.bus.CreateRequestClient<IBlobFileUploadRequest>();
                using var request = client.Create(new
                {
                    BlobName = key,
                    ContainerName = Core.Storage.Azure.Domain.Constants.BlobContainerNames.CallbackDocuments,
                    ContentType = "application/xmlkyci",
                    Name = key + ".xml",
                    Data = Encoding.UTF8.GetBytes("<xml> Kyci Connection Test </xml>"),
                    RequiresLockedStorage = false,
                    Tags = new Dictionary<string, string>()
                    {
                        { Core.Storage.Azure.Domain.Constants.BlobTags.Date, DateTime.Now.ToString(Easy.Domain.Common.Defaults.DefaultDateTimeFormatIso) }
                    }
                });

                var response = await request.GetResponse<IBlobFileUploadResponse<string>>();
                var repsId = response.Message.Id;
                blobsCon = true;
            }
            catch (Exception ex)
            {
                blobsCon = false;
                errorsSb.AppendLine(ex.ToString());
            }

            return this.Ok(new
            {
                Mongo = mongoCon,
                Redis = redisCon,
                Sql = sqlCon,
                Sb = sbCon,
                KeyV = keyvCon,
                Blobs = blobsCon,
                Errors = errorsSb.ToString()
            });
        }
    }

    internal class TestMongoCollection : IMongoBase
    {
        public string Id { get; set; }

        public string Username { get; set; }

        public DateTime Timestamp { get; set; }

        public object Data { get; set; }

        public void Apply<TSource, TTarget>(TSource source, TTarget target)
        {
            throw new NotImplementedException();
        }

        public object GetId()
        {
            return this.Id;
        }
    }
}

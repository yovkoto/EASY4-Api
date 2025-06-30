namespace Light.Easy.Gateway.Api.Controllers
{
    using Azure.Identity;
    using Azure.Security.KeyVault.Secrets;
    using Light.Easy.Booking.DataAccess;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using MassTransit;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Hosting;
    using System;
    using System.Threading.Tasks;

    [ApiController]
    [Route("[controller]")]
    public class ConnectivityController : ControllerBase
    {
        private readonly ICache cache;
        private readonly IHostEnvironment hostEnvironment;
        private readonly IMongoService mongoService;
        private readonly BookingDbContext db;
        private readonly IBus bus;
        private readonly SecretClient client;

        public ConnectivityController(IHostEnvironment hostEnvironment, IMongoService mongoService, ICache cache, BookingDbContext db, IBus bus)
        {
            this.hostEnvironment = hostEnvironment;

            this.mongoService = mongoService;
            this.cache = cache;
            this.db = db;
            this.bus = bus;

            string keyVaultName = Environment.GetEnvironmentVariable("KEY_VAULT_NAME");
            var kvUri = "https://" + keyVaultName + ".vault.azure.net";
            var client = new SecretClient(new Uri(kvUri), new DefaultAzureCredential());
            this.client = client;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            if (this.hostEnvironment.IsProduction())
            {
                return this.NotFound();
            }

            bool mongoCon = false,
                redisCon = false,
                sqlCon = false,
                sbCon = false,
                keyvCon = false;

            string key = Guid.NewGuid().ToString();

            try
            {
                await this.mongoService.AddAsync<TestMongoCollection>(new TestMongoCollection() { Id = key });
                await this.mongoService.DeleteAsync<TestMongoCollection>(key);

                mongoCon = true;
            }
            catch
            {
                mongoCon = false;
            }

            try
            {
                await this.cache.SetObjectAsync(key, new TestMongoCollection() { Id = key });
                await this.cache.RemoveAsync(key);

                redisCon = true;
            }
            catch
            {
                redisCon = false;
            }

            try
            {
                await this.db.Database.OpenConnectionAsync();
                await this.db.Database.CloseConnectionAsync();

                sqlCon = true;
            }
            catch
            {
                sqlCon = false;
            }

            try
            {
                await this.bus.Publish(new TestMongoCollection() { Id = key });

                sbCon = true;
            }
            catch
            {
                sbCon = false;
            }

            try
            {
                await this.client.SetSecretAsync(new KeyVaultSecret(key, key));
                await this.client.StartDeleteSecretAsync(key);

                keyvCon = true;
            }
            catch
            {
                keyvCon = false;
            }

            return this.Ok(new { mongoCon, redisCon, sqlCon, sbCon, keyvCon });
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

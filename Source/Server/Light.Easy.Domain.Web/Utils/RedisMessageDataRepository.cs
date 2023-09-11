namespace Light.Easy.Domain.Web.Utils
{
    using System;
    using System.IO;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;
    using MassTransit.MessageData;
    using StackExchange.Redis;

    public class RedisMessageDataRepository : IMessageDataRepository
    {
        private const int ExpireMinutes = 10;
        private readonly IDatabase db;

        public RedisMessageDataRepository(string connectionString)
        {
            ConnectionMultiplexer redis = ConnectionMultiplexer.Connect(connectionString);
            this.db = redis.GetDatabase();
        }

        public async Task<Stream> Get(Uri address, CancellationToken cancellationToken = default)
        {
            string id = address.ToString();
            string content = await this.db.StringGetAsync(id);
            var ms = content == null ? new MemoryStream(Encoding.UTF8.GetBytes(string.Empty)) : new MemoryStream(Convert.FromBase64String(content));
            ms.Seek(0, SeekOrigin.Begin);
            return ms;
        }

        public async Task<Uri> Put(Stream stream, TimeSpan? timeToLive = null, CancellationToken cancellationToken = default)
        {
            using var ms = new MemoryStream();
            await stream.CopyToAsync(ms);
            string id = string.Format("urn:redis:{0}_{1}", DateTime.Now.ToString("yyyymmdd"), Guid.NewGuid().ToString());
            await this.db.StringSetAsync(id, Convert.ToBase64String(ms.ToArray()), expiry: TimeSpan.FromMinutes(ExpireMinutes));
            return new Uri(id);
        }
    }
}

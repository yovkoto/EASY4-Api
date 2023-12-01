namespace Light.Easy.Domain.Web.Utils
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Configuration;
    using MassTransit.MessageData;
    using StackExchange.Redis;

    public class RedisMessageDataRepository : IMessageDataRepository
    {
        private const int ExpireMinutes = 10;
        private readonly IDatabase db;
        private Timer cleanupTimer;

        public RedisMessageDataRepository(string connectionString, EasyCleanUp easyCleanUpConfig)
        {
            ConnectionMultiplexer redis = ConnectionMultiplexer.Connect(connectionString);

            this.db = redis.GetDatabase();
        }

        //public RedisMessageDataRepository(string connectionString, EasyCleanUp easyCleanUpConfig)
        //{
        //    ConnectionMultiplexer redis = ConnectionMultiplexer.Connect(connectionString);
        //    var server = redis.GetServer(connectionString);

        //    this.db = redis.GetDatabase();

        //    if (easyCleanUpConfig == null || easyCleanUpConfig.KeyPattern == null)
        //    {
        //        // No clean up setup provided
        //        return;
        //    }

        //    var keys = server.Keys(pattern: easyCleanUpConfig.KeyPattern);

        //    // Should be set to property in order not to be disposed and stop working
        //    this.cleanupTimer = this.InitTimer(keys, easyCleanUpConfig.DaysToLive, easyCleanUpConfig.CleanUpFrequencyInDays);
        //}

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

        private Timer InitTimer(IEnumerable<RedisKey> keys, int daysToLive, int frequencyInDays)
        {
            TimerCallback callback = (state) =>
            {
                this.ExecCleanUp(keys, daysToLive);
            };

            return new Timer(callback, null,
                TimeSpan.Zero, TimeSpan.FromDays(frequencyInDays));
        }

        private void ExecCleanUp(IEnumerable<RedisKey> keys, int daysToLive)
        {
            foreach (var key in keys)
            {
                var ttl = this.db.KeyTimeToLive(key);

                if (ttl != null)
                {
                    continue;
                }

                var value = this.db.StringGet(key);
                this.db.StringSet(key, value, TimeSpan.FromDays(daysToLive));
            }
        }
    }
}

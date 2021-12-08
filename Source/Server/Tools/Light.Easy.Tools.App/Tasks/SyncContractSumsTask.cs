namespace Light.Easy.Tools.App.Tasks
{
    using Dapper;
    using Light.Easy.Osf.BusinessLogic;
    using Light.Easy.Tools.App.Base;
    using Microsoft.Data.SqlClient;
    using Newtonsoft.Json;
    using StackExchange.Redis;
    using System.Threading.Tasks;

    public class SyncContractSumsTask : EasyTask
    {
        public override string Describe() => @"
Ussage: SyncContractSumsTask [dbConStr] [cacheConStr] [direction] [skipTransfer]

*** Syncs contracts sums cache => db ; db => cache

  dbConStr => database connection string
  cacheConStr => redis cache connection string
  direction => 0 for save to Db; 1 for save to cache
  skipTransfer => true - skips the transfer only list changes
";

        public override async Task Execute(string[] args)
        {
            string dbConStr = args[1];
            string redisConStr = args[2];

            TargetType target = (TargetType)int.Parse(args[3]);
            bool skipTransfer = bool.Parse(args[4]);

            var hosts = redisConStr.Split(':');
            ConnectionMultiplexer redis = await ConnectionMultiplexer.ConnectAsync(new ConfigurationOptions()
            {
                EndPoints = { { hosts[0], int.Parse(hosts[1]) } },
                Ssl = false,
                AbortOnConnectFail = true,
                SyncTimeout = 27_000,
            });

            IDatabase db = redis.GetDatabase(1);
            RedisValue json = db.StringGet("otelo:dealer:customer#99999999:4915220001061"); // osf:dealer:cs#:3437065

            var csCache = JsonConvert.DeserializeObject<ContractSummaryCache>(json);

            using (var con = new SqlConnection(dbConStr))
            {
                await con.OpenAsync();
                // con.Query<>
            }
        }
    }

    enum TargetType
    {
        Db = 0,
        Cache = 1
    }
}

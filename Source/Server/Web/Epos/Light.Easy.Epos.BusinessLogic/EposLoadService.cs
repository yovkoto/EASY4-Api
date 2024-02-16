namespace Light.Easy.Epos.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.Domain.Model;
    using Newtonsoft.Json;
    using System.Threading;

    public class EposLoadService : IEposLoadService
    {
        private const string DictKey = "epos-load";
        private const int FiveMinutes = 5;

        private readonly ICache cache;

        public EposLoadService(ICache cache)
        {
            this.cache = cache;
            this.InitializeAsync().ConfigureAwait(false);
        }

        private async Task InitializeAsync()
        {
            var allEposClients = await this.AllKeyValues();

            if (allEposClients.All(x => x.Key != Environment.MachineName))
            {
                // by default, we assume that when we start the app the epos client will be up
                EposClientData eposClientData = new EposClientData
                {
                    EposClientName = Environment.MachineName,
                    QueueLength = 0,
                    IsEposClientUp = true,
                    RequestDateTime = default,
                    ResponseDateTime = default,
                };

                string data = JsonConvert.SerializeObject(eposClientData);
                await this.cache.HashSetAsync(DictKey, Environment.MachineName, data);
            }
        }

        public async Task<KeyValuePair<string, EposClientData>> GetEposClientData(string key)
        {
            string eposClient = await this.cache.HashGetAsync<string>(DictKey, key);
            EposClientData eposData = JsonConvert.DeserializeObject<EposClientData>(eposClient);
            return new KeyValuePair<string, EposClientData>(key, eposData);
        }

        public async Task SetEposLoadData(
            string key,
            DateTime requestDateTime = default,
            DateTime responseDateTime = default,
            int numberOfFilesToIncrement = 0)
        {
            var eposLoadData = await this.GetEposClientData(key);

            eposLoadData.Value.EposClientName ??= key;

            if (numberOfFilesToIncrement != 0)
            {
                eposLoadData.Value.QueueLength += numberOfFilesToIncrement;
            }

            if (requestDateTime != default)
            {
                eposLoadData.Value.RequestDateTime = requestDateTime;
            }

            if (responseDateTime != default)
            {
                eposLoadData.Value.ResponseDateTime = responseDateTime;
            }

            string data = JsonConvert.SerializeObject(eposLoadData.Value);
            await this.cache.HashSetAsync(DictKey, key, data);
        }

        public async Task SetEposLoadData(string key,EposClientData data)
        {
            string eposData = JsonConvert.SerializeObject(data);
            await this.cache.HashSetAsync(DictKey, key, eposData);
        }

        public async Task<KeyValuePair<string, EposClientData>> GetEposClientWithLeastLoad()
        {
            IDictionary<string, EposClientData> eposClientsLoad = await this.AllKeyValues();
            return eposClientsLoad.OrderBy(x => x.Value.QueueLength).First();
        }

        public async Task<bool> CheckIsEposClientFreezeForMoreThanFiveMinutes(string key)
        {
            await this.SetEposLoadData(key, default, DateTime.Now, 0);

            var updatedEposClient = await this.GetEposClientData(key);
            TimeSpan timeDifference = updatedEposClient.Value.ResponseDateTime - updatedEposClient.Value.RequestDateTime;

            if (timeDifference.TotalMinutes > FiveMinutes)
            {
                updatedEposClient.Value.IsEposClientUp = false;
                await this.SetEposLoadData(key, updatedEposClient.Value);
                return true;
            }

            return false;
        }

        public async Task<KeyValuePair<string, EposClientData>> CheckEachEposClient(string orderId)
        {
            IDictionary<string, EposClientData> allClients = await this.AllKeyValues();
            foreach (KeyValuePair<string, EposClientData> client in allClients)
            {
                string key = $"{client.Key}:requests:{orderId}";
                string endpointName = await this.cache.GetObjectAsync<string>(key);
                if (endpointName != null)
                {
                    return client;
                }
            }

            return default;
        }

        public async Task<ICollection<KeyValuePair<string, EposClientData>>> GetAllEposClientsDown()
        {
            IDictionary<string, EposClientData> allClients = await this.AllKeyValues();
            return allClients.Where(client => client.Value.IsEposClientUp).ToList();
        }

        private async Task<IDictionary<string, EposClientData>> AllKeyValues()
        {
            Dictionary<string, EposClientData> data = new Dictionary<string, EposClientData>();
            var clients = await cache.HashGetAllAsync<string>(DictKey);

            foreach (KeyValuePair<string, string> client in clients)
            {
                EposClientData eposClientData = JsonConvert.DeserializeObject<EposClientData>(client.Value);
                data.Add(client.Key, eposClientData);
            }

            return data;
        }
    }
}

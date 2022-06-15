namespace Light.Easy.Web.Log.DataAccess
{
    using Azure.Data.Tables;
    using Light.Easy.Web.Log.Abstractions;
    using Light.Easy.Web.Log.Domain;
    using Microsoft.Extensions.Options;
    using System;
    using System.Reflection;
    using System.Threading.Tasks;

    public class LogWebRequestRepository : ILogWebRequestRepository
    {
        const string TableName = nameof(LogWebRequest);
        private readonly TableClient tableClient;

        public LogWebRequestRepository(IOptions<LogSettings> settings)
        {
            this.tableClient = new TableClient(new Uri(settings.Value.Uri), TableName, new TableSharedKeyCredential(settings.Value.AccountName, settings.Value.AccountKey));
        }

        public async Task<LogWebRequest> Add(LogWebRequest entity)
        {
            PropertyInfo[] props = entity.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var azureEntity = new TableEntity(DateTime.UtcNow.ToString("dd-MM-yyyy"), Guid.NewGuid().ToString());
            for (int i = 0; i < props.Length; i++)
            {
                if (props[i].CanWrite)
                {
                    object val = props[i].GetValue(entity);
                    if (val != null && val.GetType() == typeof(DateTime))
                    {
                        val = TimeZoneInfo.ConvertTime((DateTime)val, TimeZoneInfo.Utc);
                    }

                    azureEntity[props[i].Name] = val;
                }
            }

            await tableClient.AddEntityAsync(azureEntity);
            return entity;
        }
    }
}

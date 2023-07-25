namespace Light.Easy.Domain.Shared.Utils
{
    using System.Collections.Generic;
    using System.Linq;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    public static class HistoryHelper<T> where T : class
    {
        public static EasyList<T> CompareRecords(EasyList<MongoLogEntity> collection)
        {
            if (collection.Data.Count() == 0)
                throw new EasyException(ErrorCodes.Internal.UnknownError);

            EasyList<T> filteredData = new EasyList<T>();
            List<T> parsedEntityDataList = new List<T>();

            foreach (var mongoLogEntity in collection.Data)
            {
                string entityDataJson = mongoLogEntity.EntityData;

                if (!string.IsNullOrEmpty(entityDataJson))
                {
                    var entityData = JsonConvert.DeserializeObject<T>(entityDataJson);
                    parsedEntityDataList.Add(entityData);
                }
            }

            filteredData.Data = parsedEntityDataList;

            return filteredData;
        }
    }
}

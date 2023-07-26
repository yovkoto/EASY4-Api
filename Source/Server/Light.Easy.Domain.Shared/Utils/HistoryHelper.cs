namespace Light.Easy.Domain.Shared.Utils
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Interfaces;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    public static class HistoryHelper<T>
        where T : class, ILogHistory, new()
    {
        public static EasyList<T> CompareRecords(EasyList<MongoLogEntity> collection)
        {
            if (collection.Data.Count() == 0)
                throw new EasyException(ErrorCodes.Internal.UnknownError);

            EasyList<T> filteredData = new EasyList<T>();
            List<T> parsedEntityDataList = new List<T>();
            List<T> filterEntityDataList = new List<T>();

            foreach (var mongoLogEntity in collection.Data)
            {
                string entityDataJson = mongoLogEntity.EntityData;

                if (!string.IsNullOrEmpty(entityDataJson))
                {
                    var entityData = JsonConvert.DeserializeObject<T>(entityDataJson);
                    parsedEntityDataList.Add(entityData);
                }
            }

            for (int i = 0; i < parsedEntityDataList.Count - 1; i++)
            {
                T currentItem = parsedEntityDataList[i];
                T nextItem = parsedEntityDataList[i + 1];

                bool areEqual = CompareItems(currentItem, nextItem);

                if (!areEqual)
                    filterEntityDataList.Add(nextItem);
            }

            filteredData.Data = filterEntityDataList;

            return filteredData;
        }

        private static bool CompareItems(T item1, T item2)
        {
            Type itemType = typeof(T);

            PropertyInfo[] properties = itemType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                 .Where(prop => !prop.GetCustomAttributes<HistoryCompareAttribute>(true)
                 .Any(attr => attr.Exclude == true))
                 .ToArray();

            foreach (PropertyInfo property in properties)
            {
                object value1 = property.GetValue(item1);
                object value2 = property.GetValue(item2);

                if (value1 == null && value2 == null)
                    continue;

                if (value1 == null || !value1.Equals(value2))
                    return false;
            }

            return true;
        }
    }
}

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
        public static EasyList<EntityModel<T>> CompareRecords(EasyList<MongoLogEntity> collection)
        {
            if (collection.Data.Count() == 0)
                throw new EasyException(ErrorCodes.Internal.UnknownError);

            EasyList<EntityModel<T>> filteredData = new EasyList<EntityModel<T>>();
            List<EntityModel<T>> parsedEntityDataList = new List<EntityModel<T>>();
            List<EntityModel<T>> filterEntityDataList = new List<EntityModel<T>>();

            foreach (var mongoLogEntity in collection.Data)
            {
                string entityDataJson = mongoLogEntity.EntityData;

                if (string.IsNullOrEmpty(entityDataJson))
                    throw new Exception(ErrorCodes.Internal.EntityNotFound);

                Dictionary<string, object> entityData = JsonConvert.DeserializeObject<Dictionary<string, object>>(entityDataJson);
                parsedEntityDataList.Add(new EntityModel<T>()
                {
                    Username = mongoLogEntity.Username,
                    Type = mongoLogEntity.Type,
                    EntityData = entityData,
                });
            }

            for (int i = 0; i < parsedEntityDataList.Count - 1; i++)
            {
                EntityModel<T> currentItem = parsedEntityDataList[i];
                EntityModel<T> nextItem = parsedEntityDataList[i + 1];

                Dictionary<string, object> changedFields = CompareItems(currentItem, nextItem);

                if (changedFields.Count > 0)
                {
                    nextItem.EntityData = changedFields;
                    filterEntityDataList.Add(nextItem);
                }
            }

            filteredData.Data = filterEntityDataList;

            return filteredData;
        }

        private static Dictionary<string, object> CompareItems(EntityModel<T> item1, EntityModel<T> item2)
        {
            Type entityType = typeof(T);
            Type modelType = typeof(EntityModel<T>);

            Dictionary<string, object> changedFields = new Dictionary<string, object>();

            PropertyInfo[] entityProperties = entityType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(prop => !prop.GetCustomAttributes<HistoryCompareAttribute>(true)
                .Any(attr => attr.Exclude))
                .ToArray();

            for (int i = 0; i < entityProperties.Length; i++)
            {
                string propertyName = entityProperties[i].Name;

                if (item1.EntityData.TryGetValue(propertyName, out object value1) &&
                    item2.EntityData.TryGetValue(propertyName, out object value2))
                {
                    if (!Equals(value1, value2))
                        changedFields[propertyName] = value2;
                }
            }

            if (changedFields.Count > 0)
            {
                if (item2.EntityData.ContainsKey("ChangedBy"))
                {
                    object changedBy = item2.EntityData["ChangedBy"];
                    changedFields["ChangedBy"] = changedBy;
                }

                object changed = item2.EntityData["Changed"];
                changedFields["Changed"] = changed;
            }

            return changedFields;
        }
    }

    public class EntityModel<T>
    {
        public string Key { get; set; }

        public string? Username { get; set; }

        public string State { get; set; }

        public string? Type { get; set; }

        public Dictionary<string, object> EntityData { get; set; }
    }
}

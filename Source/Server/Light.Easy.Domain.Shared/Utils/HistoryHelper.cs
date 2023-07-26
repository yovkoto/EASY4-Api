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

                if (!string.IsNullOrEmpty(entityDataJson))
                {
                    var entityData = JsonConvert.DeserializeObject<T>(entityDataJson);
                    EntityModel<T> entityModel = new EntityModel<T>()
                    {
                        Key = mongoLogEntity.Key,
                        Username = mongoLogEntity.Username,
                        State = mongoLogEntity.State,
                        Type = mongoLogEntity.Type,
                        EntityData = entityData,
                    };
                    parsedEntityDataList.Add(entityModel);
                }
            }

            for (int i = 0; i < parsedEntityDataList.Count - 1; i++)
            {
                EntityModel<T> currentItem = parsedEntityDataList[i];
                EntityModel<T> nextItem = parsedEntityDataList[i + 1];

                bool areEqual = CompareItems(currentItem, nextItem);

                if (!areEqual)
                    filterEntityDataList.Add(nextItem);
            }

            filteredData.Data = filterEntityDataList;

            return filteredData;
        }

        private static bool CompareItems(EntityModel<T> item1, EntityModel<T> item2)
        {
            Type entityType = typeof(T);
            Type modelType = typeof(EntityModel<T>);

            PropertyInfo[] modelProperties = modelType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(prop => prop.Name != "EntityData")
                .ToArray();

            foreach (PropertyInfo modelProperty in modelProperties)
            {
                object value1 = modelProperty.GetValue(item1);
                object value2 = modelProperty.GetValue(item2);

                if (!Equals(value1, value2))
                    return false;
            }

            PropertyInfo[] entityProperties = entityType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(prop => !prop.GetCustomAttributes<HistoryCompareAttribute>(true)
                .Any(attr => attr.Exclude))
                .ToArray();

            foreach (PropertyInfo entityProperty in entityProperties)
            {
                object value1 = entityProperty.GetValue(item1.EntityData);
                object value2 = entityProperty.GetValue(item2.EntityData);

                if (!Equals(value1, value2))
                    return false;
            }

            return true;
        }
    }

    public class EntityModel<T>
    {
        public string Key { get; set; }
        public string? Username { get; set; }
        public string State { get; set; }
        public string? Type { get; set; }
        public T EntityData { get; set; }
    }
}

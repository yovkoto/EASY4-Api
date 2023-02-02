namespace Light.Easy.Cable.Domain.Model
{
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using System;
    using System.Collections.Generic;
    using System.Text.Json.Serialization;

    public class PortfolioProperty
    {
        public string name { get; set; }
        public string displayName { get; set; }
        public object value { get; set; }
        public string displayValue { get; set; }
        public string type { get; set; }

        public static readonly string PropertyCostGerman = "CALLING_COSTS_GERMAN_LANDLINE";
        public static readonly string PropertyCostKD = "CALLING_COSTS_KD";
        public static readonly string PropertyName = "NAME_TM";
        public static readonly string PropertySegment = "SEGMENT";
        public static readonly string PropertySpeedUpstream = "SPEED_UPSTREAM";
        public static readonly string PropertyMinContractDuration = "MINIMUM_CONTRACT_DURATION";
        public static readonly string PropertySpeedDownstream = "SPEED_DOWNSTREAM";
        public static readonly string PropertyCostGermanMobile = "CALLING_COSTS_GERMAN_MOBILE";
        public static readonly string PropertyCostAbroad = "CALLING_COSTS_ABROAD";
        public static readonly string PropertyCostSheetTm = "SHEET_TM";
    }

    public class PortfolioRoot : ICacheable
    {
        public Portfolio portfolio { get; set; }

        public string Key
        {
            get
            {
                return $"{ContainerContext.Current.Configuration.AppKey}:portfolio";
            }
        }
    }

    public class Portfolio
    {
        public List<PortfolioProduct> cable { get; set; }

        public List<PortfolioProduct> dsl { get; set; }
    }

    public class Selection
    {
        public List<Element> portfolio { get; set; }
    }

    public class ApiPortfolio : BaseModelContext<string>, IContainsError
    {
        public Portfolio portfolio { get; set; }
    }

    public class AvailabilityPutResponse
    {
        public ApiPortfolio selection { get; set; }
    }

    public class EmptyArrayOrDictionaryConverter : Newtonsoft.Json.JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType.IsAssignableFrom(typeof(Dictionary<string, object>));
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            JToken token = JToken.Load(reader);
            if (token.Type == JTokenType.Object)
            {
                return token.ToObject(objectType);
            }
            else if (token.Type == JTokenType.Array)
            {
                if (!token.HasValues)
                {
                    // create empty dictionary
                    return Activator.CreateInstance(objectType);
                }
            }

            throw new JsonSerializationException("Object or empty array expected");
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            serializer.Serialize(writer, value);
        }
    }
}

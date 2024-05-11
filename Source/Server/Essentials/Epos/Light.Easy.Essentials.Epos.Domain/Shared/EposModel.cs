namespace Light.Easy.Essentials.Epos.Domain.Shared
{
    using System;
    using System.Diagnostics.CodeAnalysis;
    using System.IO;
    using System.Threading.Tasks;
    using System.Xml.Serialization;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Common.Models;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    [XmlInclude(typeof(Dsl.CustomerLoginRequest))]
    [XmlInclude(typeof(Dsl.AvailabilityRequest))]
    public abstract class EposModel : IEposModel
    {
        // every object which is initator of an epos operation has to implement this method
        // - it should return success data as object
        // - or ApiError
        public abstract EposResult Parse(EposCacheItem item);

        /// <summary>
        /// Represents the type of the data model being expected. e.g. AvailabilityResponse 
        /// </summary>
        public abstract Type TargetType { get; }

        public object Target { get; set; }

        public T GetTarget<T>() => (T)this.Target;
    }

    public interface IEposModel
    {
        EposResult Parse(EposCacheItem item);
    }

    public interface IEposResponse
    { 
        
    }

    /// <summary>
    /// Every epos request will result in one of the following states - error or success. In case of error the ApiError object should be filled with some usefull information, otherwise extract usefull data in Data.
    /// </summary>
    public class EposResult
    { 
        /// <summary>
        /// Will carry any error information.
        /// </summary>
        public ApiError Error { get; set; }

        /// <summary>
        /// Contains the extracted EPOS data.
        /// </summary>
        public object Data { get; set; }

        /// <summary>
        /// Should containe the desired result after modifications.
        /// </summary>
        public object Result { get; set; }

        [JsonIgnore]
        public bool Ok => Error == null;
    }

    public class EposResultJsonConverter : JsonConverter<EposResult>
    {
        public override EposResult ReadJson(JsonReader reader, Type objectType, [AllowNull] EposResult existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }

        public override void WriteJson(JsonWriter writer, [AllowNull] EposResult value, JsonSerializer serializer)
        {
            JToken t = JToken.FromObject(value.Ok ? value.Data : value.Error);

            JObject o = (JObject)t;

            o.WriteTo(writer);
        }
    }

    public static class EposModelExtensions
    {
        public static string ToXml(this IEposModel data) => data.SerializeToXmlString();

        public static Stream XmlToStream(this IEposModel data) => data.SerializeToXmlString().ToMemmoryStream();

        public static string ToXml(this object data) => data.SerializeToXmlString(data.GetType());

        public static Stream XmlToStream(this object data) => data.SerializeToXmlString(data.GetType()).ToMemmoryStream();
    }
}

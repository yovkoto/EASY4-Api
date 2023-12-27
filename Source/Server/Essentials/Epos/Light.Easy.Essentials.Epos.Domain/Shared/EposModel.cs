namespace Light.Easy.Essentials.Epos.Domain.Shared
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;
    using System.Xml.Serialization;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Common.Models;

    [XmlInclude(typeof(Dsl.CustomerLoginRequest))]
    [XmlInclude(typeof(Dsl.AvailabilityRequest))]
    public abstract class EposModel : IEposModel
    {
        // every object which is initator of an epos operation has to implement this method
        // - it should return success data as object
        // - or ApiError
        public abstract EposResult Parse(EposCacheItem item);

        /// <summary>
        /// 
        /// </summary>
        public Type Target { get; }
    }

    public interface IEposModel
    {
        EposResult Parse(EposCacheItem item);
    }

    /// <summary>
    /// Every epos request will result in one of the following states - error or success. In case of error the ApiError object should be filled with some usefull information, otherwise extract usefull data in Data.
    /// </summary>
    public class EposResult
    { 
        public ApiError Error { get; set; }

        public object Data { get; set; }
    }

    public static class EposModelExtensions
    {
        public static Stream XmlToStream(this IEposModel data) => data.SerializeToXmlString().ToMemmoryStream();

        public static Stream XmlToStream(this object data) => data.SerializeToXmlString(data.GetType()).ToMemmoryStream();
    }
}

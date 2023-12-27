namespace Light.Easy.Essentials.Epos.Domain.Shared
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;
    using System.Xml.Serialization;
    using Light.Easy.Domain.Common.Extensions;

    [XmlInclude(typeof(Dsl.CustomerLoginRequest))]
    public class EposModel : IEposModel
    {
    }

    public interface IEposModel
    {
        //Stream XmlToStream();
    }

    public static class EposModelExtensions
    {
        public static Stream XmlToStream(this IEposModel data) => data.SerializeToXmlString().ToMemmoryStream();

        public static Stream XmlToStream(this object data) => data.SerializeToXmlString(data.GetType()).ToMemmoryStream();
    }
}

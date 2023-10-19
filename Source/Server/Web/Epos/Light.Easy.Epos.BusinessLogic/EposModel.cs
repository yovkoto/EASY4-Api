namespace Light.Easy.Epos.BusinessLogic
{
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Domain.Common.Extensions;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;

    public class EposModel : IEposModel
    {
        public Stream XmlToStream() => this.SerializeToXmlString().ToMemmoryStream();
    }
}

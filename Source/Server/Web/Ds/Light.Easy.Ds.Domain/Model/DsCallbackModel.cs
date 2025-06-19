namespace Light.Easy.Ds.Domain.Model
{
    using Light.Easy.Domain.Common.Attributes;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    public class DsCallbackModel
    {
        [LogReduce(LogLength = true)]
        public string Pdf { get; set; }

        public string OrderId { get; set; }

        public string CallbackUrl { get; set; }

        public bool SecurityCheckFailed { get; set; }
    }
}

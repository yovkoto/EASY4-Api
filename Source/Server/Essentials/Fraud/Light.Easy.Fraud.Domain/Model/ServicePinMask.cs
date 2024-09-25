namespace Light.Easy.Fraud.Domain.Model
{
    using Light.Easy.Domain.Common.Models;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    public class ServicePinMask : ContainsErrorBase
    {
        public int[] Indices { get; set; }
    }
}

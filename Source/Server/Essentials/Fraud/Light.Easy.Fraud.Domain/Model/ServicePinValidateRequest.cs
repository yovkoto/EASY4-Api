namespace Light.Easy.Fraud.Domain.Model
{
    using Light.Easy.Domain.Shared.Models.Base;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// This model will be used to validate 2-6 input against the rewmote api.
    /// </summary>
    public class ServicePinValidateRequest 
    {
        public IndexValueModel[] PartialPin { get; set; }
    }
}

namespace Light.Easy.Osf.Domain.PcatEx
{
    using System;
    using System.Runtime.Serialization;
    using Light.Easy.Osf.Domain.Base;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Microsoft.AspNetCore.Mvc.ModelBinding;

    public class PcatExVersionRequestModel : BaseOsfRequestModel
    {
        public string osfChannel { get; set; }

        public bool External { get; set; }
    }
}

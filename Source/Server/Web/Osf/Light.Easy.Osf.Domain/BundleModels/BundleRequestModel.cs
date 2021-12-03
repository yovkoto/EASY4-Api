namespace Light.Easy.Osf.Domain.BundleModels
{
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Microsoft.AspNetCore.Mvc.ModelBinding;
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using System.Text;

    public class BundleRequestModel : IOsfRequestModel
    {
        public string correlationId { get; set; }

        public string originator { get; set; }

        [BindNever]
        public Guid operationId { get; set; } = Guid.NewGuid();

        [BindNever]
        public Guid? parentOperationId { get; set; } = null;
    }
}

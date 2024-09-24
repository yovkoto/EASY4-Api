namespace Light.Easy.Osf.Domain.Base
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Runtime.Serialization;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Microsoft.AspNetCore.Mvc.ModelBinding;

    public class BaseOsfRequestModel : IOsfRequestModel
    {
        [BindNever]
        [IgnoreDataMember]
        public Guid OperationId { get; set; } = Guid.NewGuid();

        [BindNever]
        [IgnoreDataMember]
        public Guid? ParentOperationId { get; set; } = null;

        [Required]
        public string Originator { get; set; } = "easyportal";

        public bool SkipOsfProperties { get; set; } = false;
    }
}

namespace Light.Easy.Osf.Domain.CustomerSearchModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Runtime.Serialization;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Microsoft.AspNetCore.Mvc.ModelBinding;

    public class CustomerLegacyCableRequestModel : IOsfRequestModel, IValidatableObject
    {
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var result = new List<ValidationResult>();
            var model = new List<string> { this.id, this.deviceId };
            model.RemoveAll(x => string.IsNullOrEmpty(x));
            if (model.Count == 0)
            {
                result.Add(new ValidationResult(
                    $"At least one of the fields are mandatory" +
                    $"- {nameof(this.id)}," +
                    $"{nameof(this.deviceId)}"));
            }

            return result;
        }

        public string id { get; set; }

        [BindNever]
        [IgnoreDataMember]
        public Guid OperationId { get; set; } = Guid.NewGuid();

        [BindNever]
        [IgnoreDataMember]
        public Guid? ParentOperationId { get; set; } = null;

        [Required]
        public string Originator { get; set; } = "easyportal";

        public string deviceId { get; set; }
    }
}

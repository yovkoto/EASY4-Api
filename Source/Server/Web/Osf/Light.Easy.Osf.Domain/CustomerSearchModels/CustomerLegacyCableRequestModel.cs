namespace Light.Easy.Osf.Domain.CustomerSearchModels
{

    using Light.Easy.Osf.Domain.Common.Interfaces;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Runtime.Serialization;

    public class CustomerLegacyCableRequestModel : IOsfRequestModelWithOperationId, IValidatableObject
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

        [IgnoreDataMember]
        public Guid operationId { get; set; } = Guid.NewGuid();

        [IgnoreDataMember]
        public Guid? parentOperationId { get; set; }

        [Required]
        public string correlationId { get; set; }
        [Required]
        public string originator { get; set; }

        public string deviceId { get; set; }
    }
}

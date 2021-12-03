namespace Light.Easy.Osf.Domain.InstalledBaseModels
{
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Microsoft.AspNetCore.Mvc.ModelBinding;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Runtime.Serialization;

    public class InstalledBaseSearchRequestModel : IOsfRequestModel, IValidatableObject
    {
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var result = new List<ValidationResult>();
            var model = new List<string> { this.id, this.phoneNumber };
            model.RemoveAll(x => string.IsNullOrEmpty(x));
            if (model.Count == 0)
            {
                result.Add(new ValidationResult(
                    $"At least one of the fields are mandatory" +
                    $" {nameof(this.id)}," +
                    $" {nameof(this.phoneNumber)}"));
            }
            return result;
        }

        [BindNever]
        public Guid operationId { get; set; } = Guid.NewGuid();

        [BindNever]
        public Guid? parentOperationId { get; set; } = null;

        public string id { get; set; }

        [Required]
        public string originator { get; set; }

        [Required]
        public string correlationId { get; set; }

        public string phoneNumber { get; set; }
    }
}


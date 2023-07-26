namespace Light.Easy.Osf.Domain.InstalledBaseModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Runtime.Serialization;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Microsoft.AspNetCore.Mvc.ModelBinding;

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
        [IgnoreDataMember]
        public Guid operationId { get; set; } = Guid.NewGuid();

        [BindNever]
        [IgnoreDataMember]
        public Guid? parentOperationId { get; set; } = null;

        public string id { get; set; }

        public string originator { get; set; } = "easyportal";

        public string phoneNumber { get; set; }
    }
}


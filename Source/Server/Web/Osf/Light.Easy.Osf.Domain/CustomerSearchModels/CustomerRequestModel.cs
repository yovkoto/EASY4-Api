namespace Light.Easy.Osf.Domain.CustomerSearchModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Runtime.Serialization;
    using Light.Easy.Osf.Domain.Base;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Microsoft.AspNetCore.Mvc.ModelBinding;

    public class CustomerRequestModel : BaseOsfRequestModel, IValidatableObject
    {
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var result = new List<ValidationResult>();
            var model = new List<string> { this.id, this.phoneNumber };
            model.RemoveAll(x => string.IsNullOrEmpty(x));
            if (model.Count == 0)
            {
                model = new List<string> { this.givenName, this.familyName, this.birthDate, this.postalCode };
                var modelComplex = model.Count;
                model.RemoveAll(x => string.IsNullOrEmpty(x));
                if (model.Count == 0 || model.Count != modelComplex)
                {
                    result.Add(new ValidationResult(
                    $"At least one of the fields are mandatory" +
                    $"- {nameof(this.id)}," +
                    $"{nameof(this.phoneNumber)}" +
                    $" Or all of the fields -" +
                    $"{nameof(this.givenName)}," +
                    $"{nameof(this.familyName)}," +
                    $"{nameof(this.birthDate)}," +
                    $"{nameof(this.postalCode)}"));
                }
            }

            return result;
        }

        public string id { get; set; }

        [BindNever] // not be shown in swagger
        [IgnoreDataMember] // not serialize in parameters body
        public Guid OperationId { get; set; } = Guid.NewGuid();

        [BindNever] // not be shown in swagger
        [IgnoreDataMember] // not serialize in parameters body
        public Guid? ParentOperationId { get; set; } = null;

        public string Originator { get; set; } = "easyportal";

        public string subscriberNumber { get; set; }

        public string phoneNumber { get; set; }

        public string givenName { get; set; }

        public string familyName { get; set; }

        public string birthDate { get; set; }

        public string street { get; set; }

        public string postalCode { get; set; }

        public string city { get; set; }

        public string street1 { get; set; }

        public string street2 { get; set; }
    }
}

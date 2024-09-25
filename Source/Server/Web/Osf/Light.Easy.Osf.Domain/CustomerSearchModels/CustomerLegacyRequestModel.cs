namespace Light.Easy.Osf.Domain.CustomerSearchModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Runtime.Serialization;
    using Light.Easy.Osf.Domain.Base;
    using Light.Easy.Osf.Domain.Common.Enums;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Microsoft.AspNetCore.Mvc.ModelBinding;

    public class CustomerLegacyRequestModel : BaseOsfRequestModel, IValidatableObject
    {
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var result = new List<ValidationResult>();
            if (this.accountName == EOsfAccounNameValues.Cable.ToString())
            {
                var model = new List<string> { this.id, this.deviceId };
                model.RemoveAll(x => string.IsNullOrEmpty(x));
                if (model.Count == 0)
                {
                    result.Add(new ValidationResult(
                        $"At least one of the fields are mandatory" +
                        $"- {nameof(this.id)}," +
                        $"{nameof(this.deviceId)}"));
                }
            }
            else if (this.accountName == EOsfAccounNameValues.Fixed.ToString())
            {
                var model = new List<string> { this.id, this.phoneNumber, this.barCode };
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
                        $"{nameof(this.phoneNumber)}," +
                        $"{nameof(this.barCode)}" +
                        $" Or all of the fields -" +
                        $"{nameof(this.givenName)}," +
                        $"{nameof(this.familyName)}," +
                        $"{nameof(this.birthDate)}," +
                        $"{nameof(this.postalCode)}"));
                    }
                }
            }
            else if (this.accountName == EOsfAccounNameValues.Mobile.ToString())
            {
                var model = new List<string> { this.id, this.subscriberNumber, this.equipmentNumber };
                model.RemoveAll(x => string.IsNullOrEmpty(x));
                if (model.Count == 0)
                {
                    model = new List<string> { this.givenName, this.familyName, this.birthDate, this.postalCode };
                    var modelComplex = model.Count;
                    model.RemoveAll(x => string.IsNullOrEmpty(x));
                    if (model.Count != 0 || model.Count != modelComplex)
                    {
                        result.Add(new ValidationResult(
                        $"At least one of the fields are mandatory" +
                        $"- {nameof(this.id)}," +
                        $"{nameof(this.subscriberNumber)}," +
                        $"{nameof(this.equipmentNumber)}" +
                        $" Or all of the fields -" +
                        $"{nameof(this.givenName)}," +
                        $"{nameof(this.familyName)}," +
                        $"{nameof(this.birthDate)}," +
                        $"{nameof(this.postalCode)}"));
                    }
                }
            }

            return result;
        }

        [BindNever]
        [IgnoreDataMember]
        public Guid OperationId { get; set; } = Guid.NewGuid();

        [BindNever]
        [IgnoreDataMember]
        public Guid? ParentOperationId { get; set; } = null;

        public string id { get; set; }

        public string Originator { get; set; } = "easyportal";

        [Required]
        public string accountName { get; set; }

        public string subscriberNumber { get; set; }

        public string equipmentNumber { get; set; }

        public string phoneNumber { get; set; }

        public string barCode { get; set; }

        public string deviceId { get; set; }

        public string givenName { get; set; }

        public string familyName { get; set; }

        public string birthDate { get; set; }

        public string street { get; set; }

        public string city { get; set; }

        public string postalCode { get; set; }

        public string Street1 { get; set; }
    }
}

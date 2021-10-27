namespace Light.Easy.Osf.Domain.CustomerSearchModels
{
    using Light.Easy.Osf.Domain.Common;
    using Light.Easy.Osf.Domain.Common.Enums;
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Runtime.Serialization;
    using System.Text;

    public class CustomerLegacyRequestModel : IOsfRequestModel, IValidatableObject
    {
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var result = new List<ValidationResult>();
            var model = new List<string> { this.id, this.subscriberNumber, this.equipmentNumber, phoneNumber, barCode, deviceId };
            model.RemoveAll(x => string.IsNullOrEmpty(x));
            if (model.Count == 0)
            {
                model = new List<string> { this.givenName, this.familyName, this.birthDate };
                model.RemoveAll(x => string.IsNullOrEmpty(x));
                if (model.Count != 0)
                {
                    result.Add(new ValidationResult(
                    $"At least one of the fields are mandatory" +
                    $"- {nameof(this.id)}," +
                    $"{nameof(this.phoneNumber)}," +
                    $"{nameof(this.barCode)}," +
                    $"Or all of the fields" +
                    $"{nameof(this.givenName)}," +
                    $"{nameof(this.familyName)}," +
                    $"{nameof(this.birthDate)}," +
                    $"{nameof(this.street)}"));
                }
            }
            return result;
        }
        public string id { get; set; }

        public string correlationId { get; set; }

        public string originator { get; set; }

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

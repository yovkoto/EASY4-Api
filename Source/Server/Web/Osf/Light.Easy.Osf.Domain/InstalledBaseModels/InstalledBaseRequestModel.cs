namespace Light.Easy.Osf.Domain.InstalledBaseModels
{
    using Light.Easy.Osf.Domain.Base;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class InstalledBaseRequestModel : BaseOsfRequestModel, IValidatableObject
    {
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var result = new List<ValidationResult>();
            var model = new List<string> { this.osfCustomerId };
            model.RemoveAll(x => string.IsNullOrEmpty(x));
            if (model.Count == 0)
            {
                result.Add(new ValidationResult(
                    $" At least one of the fields are mandatory -" +
                    $" {nameof(this.osfCustomerId)}"));
            }

            return result;
        }

        public string osfCustomerId { get; set; }

        public string phoneNumber { get; set; }
    }
}

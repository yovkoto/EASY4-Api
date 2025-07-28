namespace Light.Easy.Osf.Domain.getNBAModels
{
    using Light.Easy.Osf.Domain.Base;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class GetNBARequestModel : BaseOsfRequestModel, IValidatableObject
    {
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var result = new List<ValidationResult>();

            // var model = new List<string> { this.osfCustomerId };
            // model.RemoveAll(x => string.IsNullOrEmpty(x));
            // if (model.Count == 0)
            // {
            //    result.Add(new ValidationResult(
            //        $" At least one of the fields are mandatory -" +
            //        $" {nameof(this.osfCustomerId)}"));
            // }
            return result;
        }

        public NBAAccount[] Accounts { get; set; }

        [JsonProperty("VOID")]
        public string VOID { get; set; }

        public string SCClassification { get; set; }

        public string ContainerName { get; set; }

        public string Channel { get; set; }

        public string Direction { get; set; }
    }

    public class NBAAccount
    {
        public string AccountID { get; set; }

        public string SI { get; set; }
    }
}

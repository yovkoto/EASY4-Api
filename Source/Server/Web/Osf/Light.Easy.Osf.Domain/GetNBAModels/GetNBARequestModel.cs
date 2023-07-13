namespace Light.Easy.Osf.Domain.getNBAModels
{
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using Microsoft.AspNetCore.Mvc.ModelBinding;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Runtime.Serialization;
    using System.Text;

    public class GetNBARequestModel : IOsfRequestModel, IValidatableObject
    {
        [BindNever]
        [IgnoreDataMember]
        public Guid operationId { get; set; } = Guid.NewGuid();

        [BindNever]
        [IgnoreDataMember]
        public Guid? parentOperationId { get; set; } = null;

        public string originator { get; set; } = "easyportal";

        public string mobileBAN { get; set; } //Kundennummer

        public string si { get; set; } = "MobileBAN";

        [JsonProperty("VOID")]
        public string VOID { get; set; } //VOID without _KS

        public string scClassification { get; set; } = "SK";

        public string containerName { get; set; } = "ACC_PI10_SP2_OSF";

        public string channel { get; set; } // Online or Offline Dealer

        public string direction { get; set; } = "Inbound";

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var result = new List<ValidationResult>();
            //var model = new List<string> { this.osfCustomerId };
            //model.RemoveAll(x => string.IsNullOrEmpty(x));
            //if (model.Count == 0)
            //{
            //    result.Add(new ValidationResult(
            //        $" At least one of the fields are mandatory -" +
            //        $" {nameof(this.osfCustomerId)}"));
            //}
            return result;
        }


    }
}

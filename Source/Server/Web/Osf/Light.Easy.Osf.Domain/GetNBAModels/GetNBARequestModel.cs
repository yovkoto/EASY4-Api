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

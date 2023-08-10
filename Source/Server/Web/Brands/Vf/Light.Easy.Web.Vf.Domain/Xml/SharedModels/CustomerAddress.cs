namespace Light.Easy.Web.Vf.Domain.Xml.SharedModels
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Shared.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System;
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels.Constants;

    [Serializable]
    public class CustomerAddress
    {
        [MaxLength(40, ErrorMessageResourceName = "FieldLengthMaxErrMsgFormat", ErrorMessageResourceType = typeof(Validation))]
        public string street { get; set; }

        [MaxLength(5, ErrorMessageResourceName = "FieldLengthMaxErrMsgFormat", ErrorMessageResourceType = typeof(Validation))]
        public string nr { get; set; }
        public string nre { get; set; }
        public string zip { get; set; }

        [MaxLength(40, ErrorMessageResourceName = "FieldLengthMaxErrMsgFormat", ErrorMessageResourceType = typeof(Validation))]
        public string city { get; set; }
        public string additional { get; set; }
        public EHomeType homeType { get; set; }

        [MaxLength(50, ErrorMessageResourceName = "FieldLengthMaxErrMsgFormat", ErrorMessageResourceType = typeof(Validation))]
        public string details { get; set; }
        public string entranceLocation { get; set; }
        public string appartmentLocation { get; set; }
        public string floor { get; set; }
        public bool corrected { get; set; }
        public bool? failed { get; set; }
        public bool? blacklisted { get; set; }
        public Tel tel { get; set; }
        public string id { get; set; }
        public string district { get; set; }
        public string addressId { get; set; }
        public List<CustomerAddress> childs { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string citySuffixName { get; set; }
    };
}

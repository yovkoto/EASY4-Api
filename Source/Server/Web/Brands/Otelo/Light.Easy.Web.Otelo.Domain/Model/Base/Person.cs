using Light.Easy.Domain.Data.DTO.Base;
using Light.Easy.Web.Otelo.Domain.Model.Customer;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Base
{
    public class Person : BaseModel<object>
    {
        [JsonConverter(typeof(StringEnumConverter))]
        public EGender gender { get; set; }

        [JsonProperty("academic_title")]
        public string academicTitle { get; set; }

        [JsonProperty("first_name")]
        public string firstname { get; set; }

        [JsonProperty("last_name")]
        public string surname { get; set; }

        [JsonProperty("birth_date")]
        public string birthDate { get; set; }
    }
}

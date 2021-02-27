using Light.Easy.Web.Otelo.Domain.Model.Customer;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Base
{
    public class Person
    {
        public EGender gender { get; set; }

        [JsonProperty("academic_title")]
        public string academicTitle { get; set; }

        [JsonProperty("first_name")]
        public string firstName { get; set; }

        [JsonProperty("last_name")]
        public string lastName { get; set; }

        [JsonProperty("birth_date")]
        public string birthDate { get; set; }
    }
}

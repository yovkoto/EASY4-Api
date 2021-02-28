using Light.Easy.Domain.Shared.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Customer
{
    public class Customer : Base.Person
    {
        [JsonProperty("academic_title")]
        public string academicTitle { get; set; }

        [JsonProperty("contact_number")]
        public string contactNumber { get; set; }

        public Address address { get; set; }

        public string email { get; set; }

        public string password { get; set; }

        [JsonProperty("security_question")]
        public string securityQuestion { get; set; }

        [JsonProperty("security_answer")]
        public string securityAnswer { get; set; }
    }
}

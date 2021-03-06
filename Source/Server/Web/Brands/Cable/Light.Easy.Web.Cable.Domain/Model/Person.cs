using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Cable.Domain.Model
{
    public class NameSalutation
    {
        public string salutation { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }

        public string title { get; set; }
    }

    public class Person
    {
        public NameSalutation name { get; set; }

        public string email { get; set; }

        public string birthday { get; set; }

        public PhoneNumbers phoneNumbers { get; set; }
    }
}

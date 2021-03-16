namespace Light.Easy.Domain.Shared.Models
{
    using Light.Easy.Domain.Common.Enums;
    using System;

    public class Person
    {
        public ESalutation salutation { get; set; }

        public string firstname { get; set; }

        public string surname { get; set; }

        public DateTime? birthday { get; set; }
    }

    public class PersonAddress { 
        public Person person { get; set; }

        public Address address { get; set; }

        public string email { get; set; }
    }
}

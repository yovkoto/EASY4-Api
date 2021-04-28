namespace Light.Easy.Domain.Shared.Models
{
    using Light.Easy.Domain.Common.Enums;
    using System;

    public class Person
    {
        public ESalutation Salutation { get; set; }

        public string Firstname { get; set; }

        public string Surname { get; set; }

        public DateTime? Birthday { get; set; }
    }

    public class PersonAddress 
    { 
        public Person Person { get; set; }

        public Address Address { get; set; }

        public string Email { get; set; }
    }
}

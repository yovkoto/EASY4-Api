namespace Light.Easy.Domain.Shared.Models
{
    using System;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;

    public class Person : IPerson
    {
        public ESalutation Salutation { get; set; }

        public string Firstname { get; set; }

        public string Surname { get; set; }

        public DateTime? Birthday { get; set; }

        public Tel Tel { get; set; }
    }

    public interface IPerson
    {
        ESalutation Salutation { get; set; }

        string Firstname { get; set; }

        string Surname { get; set; }

        DateTime? Birthday { get; set; }
    }

    public class PersonAddressTel : Person
    {
        public Address Address { get; set; }
    }

    public class PersonAddress
    {
        public Person Person { get; set; }

        public Address Address { get; set; }

        public string Email { get; set; }

        public EActionAddressType businessOrPrivateAddress { get; set; }
    }
}

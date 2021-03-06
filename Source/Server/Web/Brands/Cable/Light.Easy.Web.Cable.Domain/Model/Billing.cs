using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Cable.Domain.Model
{
    public class Billing
    {
        public BillingAddress billingAddress { get; set; }

        public AccountHolder accountHolder { get; set; }

        public Payment payment { get; set; }
    }

    public class BillingAddress
    {
        public NameSalutation name { get; set; }
        public Address address { get; set; }
    }

    public class AccountHolder
    {
        public NameSalutation name { get; set; }

        public Address address { get; set; }

        public string email { get; set; }
    }
}

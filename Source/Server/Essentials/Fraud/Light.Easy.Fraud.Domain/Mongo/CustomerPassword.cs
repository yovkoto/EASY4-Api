namespace Light.Easy.Fraud.Domain.Mongo
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class CustomerPassword
    {
        public string Brand { get; set; }

        public string Username { get; set; }

        public string Msisdn { get; set; }

        public int Counter { get; set; }

        public string Mask { get; set; }
    }
}

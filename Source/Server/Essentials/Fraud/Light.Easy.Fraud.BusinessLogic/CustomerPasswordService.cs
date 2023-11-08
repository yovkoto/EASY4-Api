namespace Light.Easy.Fraud.BusinessLogic
{
    using Light.Easy.Fraud.Abstractions;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class CustomerPasswordService : ICustomerPasswordService
    {
        public CustomerPasswordService() { }

        public bool Mask()
        {
            return false;
        }

        public bool Validate()
        {
            return false;
        }
    }
}

namespace Light.Easy.Fraud.Domain.Mongo
{
    using Light.Easy.Fraud.Domain.Model;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class FraudCustomerLogin : FraudEntity
    {
        public PasswordMask Mask { get; set; }

        public Block Blocked { get; set; }

        public bool IsBlocked
        {
            get
            {
                if (this.Blocked == null)
                {
                    return false;
                }
                else
                {
                    return this.Blocked.Unitil > DateTime.Now;
                }
            }
        }
    }
}

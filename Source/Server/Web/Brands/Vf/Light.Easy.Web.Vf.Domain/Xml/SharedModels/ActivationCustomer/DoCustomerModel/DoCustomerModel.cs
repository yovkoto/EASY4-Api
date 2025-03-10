namespace Light.Easy.Web.Vf.Domain.Xml.SharedModels.ActivationCustomer.DoCustomerModel
{
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Common.Vodafone;
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels.Constants;
    using Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi;
    using System;
    using System.Collections.Generic;

    [Serializable]
    public class DoCustomerModel
    {
        //public ActivationCustomer data { get; set; }

        public CancellationModel cancel { get; set; }

        public SimOrderModel sim { get; set; }

        public Guid? id { get; set; }

        public Guid? orderId { get; set; }

        public Guid? parentId { get; set; }

        public string ecusername { get; set; }

        public string birthday { get; set; }

        public int withAvailability { get; set; }

        //public ActivationConsent bew { get; set; }

        public bool? bookBusinessSohoCustomers { get; set; }
        public int FraudCounter { get; set; }
        public bool tanAuthExCustomer { get; set; }
        public string Email { get; set; }

        public DateTime birthdayDate
        {
            get
            {
                if (this.birthday.IsDate())
                    return DateTime.Parse(this.birthday);
                else
                {
                    this.birthday = this.birthday.FromGerman();

                    if (this.birthday.IsDate())
                        return DateTime.Parse(this.birthday);
                }

                return new DateTime(1900, 1, 1);
            }
        }

        public string brandKey { get; set; }

        public string ecpassword { get; set; }

        public Guid receiverId { get; set; }

        public string customerId { get; set; }

        public List<string> addServices { get; set; }

        public List<string> removeServices { get; set; }

        public bool confirm { get; set; }

        public string additional { get; set; }

        public EExistingCustomerLoginMode mode { get; set; }

        public ERequestType type { get; set; }

        public bool notFromPartnercard { get; set; }

        public string newGroupMSISDN { get; set; }

        public string Msisdn
        {
            get { return this.ecusername; }
            set { this.ecusername = value; }
        }

        public EBillingType billingType { get; set; }

        public string owner { get; set; }

        public string iban { get; set; }

        public ConnectionInfo connection { get; set; }

        public MobileNumber mobileNumber { get; set; }

        public string tariffCombined { get; set; }

        public int activationType { get; set; }
    }
}

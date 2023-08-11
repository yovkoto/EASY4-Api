namespace Light.Easy.Web.Vf.Domain.Xml.SharedModels.ActivationCustomer.DoCustomerModel
{
    using System.Collections.Generic;
    using System;
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels.Constants;

    public class ConnectionInfo
    {
        public ConnectionInfo()
        {
            this.PerformanceLog = new Dictionary<string, string>();
        }

        public Guid processId { get; set; }

        public Guid orderId { get; set; }

        public Guid poolId { get; set; }

        public Guid taskId { get; set; }

        public Guid connectionId { get; set; }

        public Guid windowId { get; set; }

        public string receiverId { get; set; }

        public ERequestType type { get; set; }

        public ERequestType innerType { get; set; }

        public string username { get; set; }

        public bool? bookBusinessSohoCustomers { get; set; }

        public int FraudCounter { get; set; }

        public bool tanAuthExCustomer { get; set; }

        public string unitySalesId { get; set; }

        public string Email { get; set; }

        public string brandKey { get; set; }

        public string newGroupMSISDN { get; set; }

        public bool notFromPartnercard { get; set; }

        public DateTime startedFromUI { get; set; }


        public DateTime receivedInUI { get; set; }

        public Dictionary<string, string> PerformanceLog { get; set; }

        public ContractFreetextCM freeTextForCM { get; set; }

        public void AddPerformanceLog(KeyValuePair<string, string> item)
        {
            if (this.PerformanceLog == null)
                this.PerformanceLog = new Dictionary<string, string>();

            this.PerformanceLog.Add(item.Key, item.Value);
        }

        public void AddPerformanceLog(string key, string value) => 
            this.AddPerformanceLog(new KeyValuePair<string, string>(key, value));

        public void AddPerformanceLogIfExists(string key, string value)
        {
            if (this.PerformanceLog != null && this.PerformanceLog.Count > 0)
                this.AddPerformanceLog(new KeyValuePair<string, string>(key, value));
        }

        public void Init(string brandKey, string username)
        {
            this.brandKey = brandKey;
            this.username = username;
        }
    }
}

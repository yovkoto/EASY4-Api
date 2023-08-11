namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi
{
    using System.Collections.Generic;
    using System;
    using Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.Tree;
    using Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi.Constants;

    [Serializable]
    public class Contract
    {
        public DateTime contractStart { get; set; }

        public DateTime contractEnd { get; set; }

        public DateTime contractFirstActivation { get; set; }

        public string market { get; set; }

        public string contractId { get; set; }

        public string customerId { get; set; }

        public string brandKey { get; set; }

        public string msisdn { get; set; }

        public List<Document> documents { get; set; }

        public CustomerProduct bookedProduct { get; set; }

        public List<CustomerProduct> bookableProducts { get; set; }

        public List<string> bookableServices { get; set; }

        public ECustomerActionPurchase purchase { get; set; }

        public List<CustomerAction> actions { get; set; }

        public List<CustomerNba> nba { get; set; }

        public bool nbaAreBlocked { get; set; }

        public string lKeyBlockedServiceNba { get; set; }

        public bool customerSearchOrInstalledBaseFailed { get; set; }

        public bool churner { get; set; }

        public CustomerStatus status { get; set; }

        public List<PartnerGroup> groups { get; set; }

        public bool groupInfoWasNeverAsked { get; set; }

        public Consumption consumption { get; set; }

        //public List<ActivationSim> simCards { get; set; }

        public CancellationModel cancel { get; set; }

        public int countCards { get; set; }

        public MobilePhoneNumber contactMediumNumber { get; set; }

        public FixedNetPhoneNumber contactMediumFestnetzNumber { get; set; }

        public object osf { get; set; }

        public bool vvlWithCurrentTarifIsBlocked { get; set; }

        public bool vvlMitVFhardwareIsAllowed { get; set; }

        /// <summary>
        /// Rahmenvertrag, some business customers only reading purposes in the dashboard
        /// </summary>
        public string frameworkAgreementNumber { get; set; }
        public bool? frameworkAgreement { get; set; }

        public TreeItem GetSelection()
        {
            TreeItem t = new TreeItem()
            {
                children = new List<TreeItem>()
            };

            TreeItem? h = this.bookedProduct.sub == null ? null : new TreeItem()
            {
                id = this.bookedProduct.sub,
                children = new List<TreeItem>()
            };

            TreeItem p = new TreeItem()
            {
                id = this.bookedProduct.id,
                children = new List<TreeItem>()
            };

            if (this.bookedProduct.services != null)
            {
                foreach (var s in this.bookedProduct.services)
                {
                    TreeItem ss = new TreeItem() { id = s };

                    if (h == null)
                        p.children.Add(ss);
                    else
                        h.children.Add(ss);
                }
            }

            if (h != null)
                p.children.Add(h);

            t.children.Add(p);

            return t;
        }
    }
}

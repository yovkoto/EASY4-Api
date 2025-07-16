namespace Light.Easy.ContractSummary.Domain
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Models.DTO.Booking;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static Light.Easy.Domain.Common.Constants;

    public class CsProcess : ProcessDTO
    {
        public new List<CsOrder> Orders { get; set; }

        /// <summary>
        /// If true the customer id will appear on the CS
        /// </summary>
        public bool NeedsCustomerId { get; set; }

        public CsOrder GetParent()
        {
            if (this.Orders != null)
            {
                return this.Orders.Where(x => x.Id == Guid.Empty).FirstOrDefault();
            }

            return null;
        }

        public bool HasActivationTypeOnly(EActivationType type)
        {
            var all = this.Orders.Where(x => x.Id != Guid.Empty).ToList();
            var intype = this.Orders.Where(x => x.ActivationType == type && x.Id != Guid.Empty).ToList();

            return all.Count == intype.Count;
        }

        public bool HasSmartTechOneNumberExCustomer()
        {// v.g. this case does not have its own activationtype this is why it is made this way, also the tariff can be booked from
            // ex customer and from normal act we need customerID only in 1 case
            bool res = false;
            bool isFromExistingCustomer = this.Orders == null ? false : (this.Orders.Where(x => x.Id == Guid.Empty).FirstOrDefault() != null);
            if (this.Orders != null && isFromExistingCustomer)
            {
                this.Orders.ForEach(x =>
                {
                    if (x.Selection.HasItem("CIOT2F", null) != null)
                    {
                        res = true;
                    }
                });
            }

            return res;
        }

        public bool HasBrandOnly(string brand)
        {
            var intype = this.Orders.Where(x => x.BrandId == brand).ToList();

            return this.Orders.Count == intype.Count;
        }

        public string GetCustomerId(string brand = null)
        {
            if (this.Customer.Contracts != null && this.Customer.Contracts.Count() > 0)
            {
                if (!string.IsNullOrEmpty(brand) && brand == this.Customer.Contracts[0].BrandId)
                {
                    return this.Customer.Contracts[0].ContractId;
                }

                if (string.IsNullOrEmpty(brand))
                {
                    return this.Customer.Contracts[0].ContractId;
                }
            }

            return null;
            /*
            var p = this.Orders.Where(x => x.Id == Guid.Empty).FirstOrDefault();

            if (p != null)
                return p.Contract.ContractId;
            */
        }

        public bool InCurrent
        {
            get
            {
                try
                {
                    if (this.Orders.Count > 1
                        && this.HasBrandOnly(BrandKeys.Vodafone)
                        && this.HasActivationTypeOnly(EActivationType.updateContract))
                    {
                        var org = this.Orders.Where(x => x.Id == Guid.Empty).First();
                        var nex = this.Orders.Where(x => x.Id != Guid.Empty).First();

                        if (org.Selection.ProductAndHardware == nex.Selection.ProductAndHardware)
                        {
                            return true;
                        }
                    }
                }
                catch (Exception)
                {
                }

                return false;
            }
        }
    }

    public class CsOrder : OrderDTO
    {
        public new CsTree Selection { get; set; }

        public bool IsCableUnity
        {
            get
            {
                return this.BrandId == BrandKeys.Cable || this.BrandId == BrandKeys.Unity;
            }
        }

        public bool IsVfb
        {
            get
            {
                return this.BrandId == BrandKeys.VodafoneBusiness;
            }
        }

        public bool InCurrent { get; set; }
    }

    public class CsTree : Tree
    {
        public new List<CsTree> Children { get; set; }

        public string OsfKey { get; set; }

        public string BusinessUnitId { get; set; }

        public Guid OrderId { get; set; }

        public override CsTree ToSingle() => new CsTree() { Children = new List<CsTree>() { this } };

        public CsTree HasItem(string id, List<CsTree> items = null)
        {
            if (items == null)
            {
                items = new List<CsTree>() { this };
            }

            foreach (var i in items)
            {
                if (i.Id == id)
                {
                    return i;
                }

                if (i.Children != null && i.Children.Count > 0)
                {
                    var ii = this.HasItem(id, i.Children);

                    if (ii != null)
                    {
                        return ii;
                    }
                }
            }

            return null;
        }

        [JsonIgnore]
        public string ProductAndHardware
        {
            get
            {
                if (this.Children != null)
                {
                    return string.Format("{0}{1}", this.Children[0].Id, this.Children[0].Children[0].Id);
                }
                else
                {
                    return null;
                }
            }
        }
    }
}

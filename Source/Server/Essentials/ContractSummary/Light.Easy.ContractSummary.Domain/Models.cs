using Light.Easy.Domain.Shared.Models;
using Light.Easy.Models.DTO.Booking;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Light.Easy.Domain.Common.Enums;
using Light.Easy.Domain.Data.DTO;
using static Light.Easy.Domain.Common.Constants;

namespace Light.Easy.ContractSummary.Domain
{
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
                return this.Orders.Where(x => x.Id == Guid.Empty).FirstOrDefault();

            return null;
        }

        public bool HasActivationTypeOnly(EActivationType type)
        {
            var all = this.Orders.Where(x => x.Id != Guid.Empty).ToList();
            var intype = this.Orders.Where(x => x.ActivationType == type && x.Id != Guid.Empty).ToList();

            return all.Count == intype.Count;
        }

        public bool HasBrandOnly(string brand)
        {
            var intype = this.Orders.Where(x => x.BrandId == brand).ToList();

            return this.Orders.Count == intype.Count;
        }

        public string GetCustomerId()
        {
            if (this.Customer.Contracts != null && this.Customer.Contracts.Count() > 0 )
            {
                return this.Customer.Contracts[0].ContractId;
            }

            return null;
            /*
            var p = this.Orders.Where(x => x.Id == Guid.Empty).FirstOrDefault();

            if (p != null)
                return p.Contract.ContractId;
            */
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
    }

    public class CsTree : Tree
    {
        public new List<CsTree> Children { get; set; }

        public string OsfKey { get; set; }

        public string BusinessUnitId { get; set; }
    }
}

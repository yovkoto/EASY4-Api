using Light.Easy.Domain.Common.Interfaces;
using Light.Easy.Domain.Shared.Error;
using Light.Easy.Osf.Domain.InstalledBaseModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Osf.Domain.Customer
{
    public class CustomerResultModel
    {
        public string AddressId { get; set; }

        public string CustomerId { get; set; }

        public string Msisdn { get; set; }

        public ProductInventory ProductInventory { get; set; }
    }
}
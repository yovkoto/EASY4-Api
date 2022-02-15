using Light.Easy.Domain.Common.Interfaces;
using Light.Easy.Domain.Data.DTO;
using Light.Easy.Domain.Shared.Error;
using Light.Easy.Osf.Domain.InstalledBaseModels;
using Newtonsoft.Json;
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

        [JsonIgnore]
        public ProductInventory ProductInventory { get; set; }

        public List<ProductDTO> Product { get; set; }

        public void SetInventory(ProductInventory value)
        {
            this.ProductInventory = value;

            this.ParseInventory();
        }

        void ParseInventory()
        {
            foreach (var p in this.ProductInventory.products)
            { 
                
            }
        }
    }
}
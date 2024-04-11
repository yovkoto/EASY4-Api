namespace Light.Easy.Osf.Domain.Customer
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Brand;
    using Light.Easy.Osf.Domain.Common;
    using Light.Easy.Osf.Domain.getNBAModels;
    using Light.Easy.Osf.Domain.InstalledBaseModels;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    public class CustomerResultModel
    {
        public string AddressId { get; set; }

        public string CustomerId { get; set; }

        public string Birthday { get; set; }

        public string Msisdn { get; set; }

        public string BrandId { get; set; }

        public List<GetNbaResponseModelModified> TariffTips { get; set; }

        public List<CategoryNBA> TariffTipsCrossSelling { get; set; }

        public GetNBAResponseModelError TariffTipsError { get; set; }

        [JsonIgnore]
        public List<ProductInventory> ProductInventory { get; set; }

        public List<BillingAccountDetail> BillingAccountDetails { get; set; }

        public List<ProductDTO> Products { get; set; }

        public static string ConvertMSISDNtoOSFformat(string msisdn)
        {
            const string GSMPrefix = "GSM";

            if (string.IsNullOrWhiteSpace(msisdn))
            {
                throw new ArgumentException("MSISDN cannot be null, empty, or contain only whitespace.");
            }

            int firstZeroIndex = msisdn.IndexOf("0");

            if (firstZeroIndex > -1)
            {
                return GSMPrefix + msisdn.Remove(firstZeroIndex, 1);
            }
            else
            {
                throw new ArgumentException("MSISDN must start with '0'.");
            }
        }

        public void SetInventory(List<ProductInventory> value)
        {
            this.ProductInventory = value;

            this.Products = new List<ProductDTO>();

            foreach (var p in this.ProductInventory)
            {
                this.ParseInventory(p);
            }
        }

        private void ParseInventory(ProductInventory current)
        {
            // 2022-11-04 gp fix: https://lightds.atlassian.net/jira/software/projects/EO/boards/31?selectedIssue=EO-2027
            if (current.products == null || current.products.Count == 0)
            {
                return;
            }

            var pi = current.products
                .Where(x => x.ProductCategory == EOsfProductCategory.Tariff)
                .FirstOrDefault();

            // 2022-11-21 sm https://lightds.atlassian.net/jira/software/projects/EO/boards/31?selectedIssue=EO-2104
            if (pi == null)
            {
                return;
            }

            ProductDTO product = null;

            if (this.BrandId == BrandKeys.Vodafone)
            {
                VodafoneProductHardware ph = VodafoneProductHardware.Parse(pi.id);

                product = new ProductDTO()
                {
                    Id = ph.Id,
                    BrandId = OSFBookedContractCategory.GetBrandId(current.productLineCategory),
                    OsfKey = pi.productOffering == null ? pi.id : pi.productOffering.id,
                    Hardware = new List<HardwareDTO>()
                    {
                        new HardwareDTO()
                        {
                            Id = ph.Hardware
                        }
                    },
                    Options = new List<OptionDTO>()
                };
            }
            else
            {
                product = new ProductDTO()
                {
                    Id = pi.id,
                    OsfKey = pi.productOffering == null ? pi.id : pi.productOffering.id,
                    Name = pi.name,
                    Hardware = new List<HardwareDTO>(),
                    Options = new List<OptionDTO>()
                };

                var hw = current.products
                    .Where(x => x.ProductCategory == EOsfProductCategory.Hardware)
                    .ToList();

                if (hw != null)
                {
                    foreach (var h in hw)
                    {
                        product.Hardware.Add(new HardwareDTO()
                        {
                            Id = h.id,
                            OsfKey = h.productOffering != null ? h.productOffering.id : h.id,
                            Name = h.name,
                        });
                    }
                }
            }

            product.Msisdn = MsisdnHelper.ToGermanMsisdn(current.id);

            foreach (var o in current.products)
            {
                if (o.ProductCategory == EOsfProductCategory.Tariff || o.ProductCategory == EOsfProductCategory.Hardware)
                {
                    continue;
                }
                else
                {
                    // 2023-08-14 sm => Discounts included (https://lightds.atlassian.net/browse/EO-3022)
                    if (o.ProductCategory == EOsfProductCategory.Option || o.ProductCategory == EOsfProductCategory.Discount)
                    {
                        product.Options.Add(new OptionDTO()
                        {
                            Id = o.id,
                            OsfKey = o.productOffering != null ? o.productOffering.id : o.id,
                            Name = o.name,
                        });
                    }
                }
            }

            if (product != null)
            {
                this.Products.Add(product);
            }
        }

        public ProductInventory GetCurrentProduct()
        {
            // 2024-02-05 at check ProductInventory if its null https://lightds.atlassian.net/jira/software/projects/LDEV/boards/49?assignee=6305faf79278161d1937a5d3%2C712020%3A64a0a322-84cb-4126-80c7-d524649f8baf&selectedIssue=LDEV-329
            // 2022-11-21 sm check for null added https://lightds.atlassian.net/jira/software/projects/EO/boards/31?selectedIssue=EO-2084
            var product = this.ProductInventory != null
                ? this.ProductInventory
                    .Where(x => x.id != null)
                    .Where(x => MsisdnHelper.ToGermanMobile(x.id) == MsisdnHelper.ToGermanMobile(this.Msisdn))
                    .FirstOrDefault()
                : null;

            return product;
        }

        public ProductInventory GetCurrentProductDSL()
        {
            // v.g. usually FN_******
            // 2022-11-30 sm with indexof and fallback
            return this.ProductInventory
                .Where(x => x.partyId == (this.CustomerId.IndexOf("_") > 0 ? this.CustomerId.Split('_')[1] : this.CustomerId))
                .FirstOrDefault();
        }
    }
}
namespace Light.Easy.Osf.Domain.DocumentModels
{
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Data;
    using Light.Easy.Osf.Domain.Common;
    using System.Collections.Generic;
    using System.Linq;
    using System.Xml.Serialization;

    public class OsfOrder
    {
        protected MobileContractTypeDiscount[] discountField;

        protected MobileContractTypeHardware[] hardwareField;

        protected MobileContractTypeFees[] feesField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Discount")]
        public MobileContractTypeDiscount[] Discount
        {
            get
            {
                return this.discountField;
            }

            set
            {
                this.discountField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Hardware")]
        public MobileContractTypeHardware[] Hardware
        {
            get
            {
                return this.hardwareField;
            }

            set
            {
                this.hardwareField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Fees")]
        public MobileContractTypeFees[] Fees
        {
            get
            {
                return this.feesField;
            }

            set
            {
                this.feesField = value;
            }
        }

        [XmlIgnore]
        public PriceArray Prices { get; set; }

        public void AddFee(IOsfFee fee)
        {
            ArrayExtension.Append<MobileContractTypeFees>(ref this.feesField, new MobileContractTypeFees()
            {
                Name = fee.Name,
                TechType = fee.TechType,
                PriceInfo = new PriceInfoType()
                {
                    OneTimeTotalIncTax = fee.Price
                }
            });
        }

        public void RemoveFees()
        {
            this.feesField = new MobileContractTypeFees[0];
        }

        public virtual void Remove(IList<string> ids)
        {
            if (this.feesField != null)
            {
                this.feesField = this.feesField.Where(x => !ids.Contains(x.TechType)).ToArray();
            }

            if (this.hardwareField != null)
            {
                this.hardwareField = this.hardwareField.Where(x => !ids.Contains(x.TechType)).ToArray();
            }
        }

        public IEnumerable<IOsfFee> GetFees()
        {
            return this.Fees != null ? this.Fees.Select(x => new OsfFee()
            {
                Name = x.Name,
                Price = x.PriceInfo.OneTimeTotalIncTax.HasValue ? x.PriceInfo.OneTimeTotalIncTax.Value : 0
            }).ToList() : null;
        }

        public void AddHardware(IOsfHardware hardware)
        {
            ArrayExtension.Append<MobileContractTypeHardware>(ref this.hardwareField, new MobileContractTypeHardware()
            {
                Name = hardware.Name,
                PriceInfo = hardware.PriceInfo,
                Prices = hardware.Prices,
                TechType = hardware.TechType
            });
        }

        public void AddDiscount(IOsfDiscount discount)
        {
            ArrayExtension.Append<MobileContractTypeDiscount>(ref this.discountField, new MobileContractTypeDiscount()
            {
                Name = discount.Name,
                PriceInfo = discount.PriceInfo
            });
        }

        public IOsfWithPrice FindHardware(string key)
        {
            if (this.hardwareField != null)
            {
                foreach (var i in this.hardwareField)
                {
                    if (i.Key == key)
                    {
                        return i;
                    }
                }
            }

            return null;
        }

        public IEnumerable<IOsfHardware> GetHardware()
        {
            return this.hardwareField;
        }

        public IEnumerable<IOsfDiscount> GetDiscounts()
        {
            return this.discountField;
        }
    }

    public class OsfFee : IOsfFee
    {
        public string Name { get; set; }

        public decimal Price { get; set; }

        public string TechType { get; set; }
    }

    public class OsfDiscount : IOsfDiscount
    {
        public string Name { get; set; }

        public string Key { get; set; }

        public string[] Feature { get; set; }

        public PriceInfoType PriceInfo { get; set; }

        public PriceArray Prices { get; set; }

        [XmlIgnore]
        public PriceArray PricesOriginal { get; set; }

        [XmlIgnore]
        public List<OsfPropertyMap> DynamicMaps { get; set; }

        [XmlIgnore]
        public string TechType { get; set; }
    }
}

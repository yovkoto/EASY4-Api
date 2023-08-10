namespace Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;
    using System;
    using Newtonsoft.Json;

    [Table("epm_act_product")]
    public class ActivationProduct : ActivationKeyName
    {
        [ForeignKey("Family")]
        [Column("family_id")]
        public int FamilyId { get; set; }
        [JsonIgnore]
        public StructProductFamily Family { get; set; }

        [NotMapped]
        public string FamilyName { get; set; }

        [NotMapped]
        public int ProductSubCount { get; set; }

        [Column("age_validation")]
        public string AgeValidation { get; set; }


        //[Column("e_key")]
        //public string SerialKey { get; set; }

        [Column("brand_id")]
        [ForeignKey("Brand")]
        public int BrandId { get; set; }
        [JsonIgnore]
        public ActivationBrand Brand { get; set; }

        /// <summary>
        /// Credit=1, Debit=2
        /// </summary>
        [Column("creditdebit_id")]
        public int CreditDebitId { get; set; }

        /// <summary>
        /// BNT=1, VVL=2, xx=4,8,16
        /// </summary>
        [Column("businesscase_id")]
        public int BusinesCaseId { get; set; }

        [NotMapped]
        public EBusinessCase BusinesCase { get { return (EBusinessCase)this.BusinesCaseId; } set { this.BusinesCaseId = (int)value; } }

        /// <summary>
        /// Privat=1, Soho=2, Business=3
        /// </summary>
        [Column("customertype_id")]
        public int CustomerTypeId { get; set; }

        /// <summary>
        /// Act=1, Port=2, (Act&Port=3)
        /// </summary>
        [Column("activationtype_id")]
        public int ActivationTypeId { get; set; }

        [NotMapped]
        public EActivationType ActivationType { get { return (EActivationType)this.ActivationTypeId; } set { this.ActivationTypeId = (int)value; } }

        [Column("validity")]
        public string Validity { get; set; }

        [Column("sort")]
        public int Sort { get; set; }

        [Column("monthly_fee")]
        public int? MonthlyFee { get; set; }

        [Column("activation_fee")]
        public int? ActivationFee { get; set; }

        [Column("cat_id")]
        public int? CategoryId { get; set; }

        [Column("model")]
        public string Model { get; set; }

        [Column("sort_focus")]
        public int? SortFocus { get; set; }

        [Column("actionflag_valid_from")]
        public DateTime? ActionFlagValidFrom { get; set; }

        [Column("actionflag_valid_to")]
        public DateTime? ActionFlagValidTo { get; set; }

        [Column("speed")]
        public int? Speed { get; set; }

        [Column("wowi_product")]
        public bool WowiProduct { get; set; }

        public List<EBusinessCase> BusinessCasesList
        {
            get
            {
                List<EBusinessCase> result = new List<EBusinessCase>();

                foreach (EBusinessCase r in Enum.GetValues(typeof(EBusinessCase)))
                {
                    if ((this.BusinesCase & r) != 0)
                        result.Add(r);
                }

                return result;
            }
        }

        public Product ForUI()
        {
            var p = new Product()
            {
                id = this.Key,
                name = this.Name,
                activationFee = this.ActivationFee.HasValue ? Fee.FromValue(this.ActivationFee.Value, EFeeValueType.add) : null,
                monthlyFee = this.MonthlyFee.HasValue ? Fee.FromValue(this.MonthlyFee.Value, EFeeValueType.add) : null,

                activationType = this.ActivationType,
                customerType = this.CustomerType,

                //mediaType = this.MediaType,
                //type= this.ProductType,
                creditDebitType = this.CreditDebitType,
                //mnpType = this.MnpType,
                age = this.AgeValidation,

                //eKey = this.SerialKey,
                familyId = this.FamilyId,
                familySort = this.Family.Sort,
                sort = this.Sort,
                sortFocus = this.SortFocus ?? 0,
                familyName = this.Family == null ? "" : this.Family.Name,
                businessCases = this.BusinessCasesList,
                runtime = new Validity(),
                bookable = true,
                catKey = this.CategoryType.ToString(),
                speed = this.Speed,
                wowiProduct = this.WowiProduct
            };

            if (p.wowiProduct.HasValue && !p.wowiProduct.Value)
                p.wowiProduct = null;

            if (!string.IsNullOrEmpty(this.Model))
            {
                Dictionary<string, Dictionary<string, string>> prop = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, string>>>(this.Model);

                if (prop.ContainsKey(PropertyKeys.ProductUI))
                {
                    var pp = prop[PropertyKeys.ProductUI];
                    if (pp.ContainsKey(UIProperties.UIName) && !string.IsNullOrEmpty(pp[UIProperties.UIName]))
                        p.name = pp[UIProperties.UIName];
                    if (pp.ContainsKey(UIProperties.UITooltip) && !string.IsNullOrEmpty(pp[UIProperties.UITooltip]))
                        p.tooltip = pp[UIProperties.UITooltip];
                    if (pp.ContainsKey(UIProperties.UIBlister) && !string.IsNullOrEmpty(pp[UIProperties.UIBlister]))
                        p.blister = pp[UIProperties.UIBlister];
                    if (pp.ContainsKey(UIProperties.UIExtra) && !string.IsNullOrEmpty(pp[UIProperties.UIExtra]))
                        p.tooltipExtra = pp[UIProperties.UIExtra];
                }

                if (prop.ContainsKey(PropertyKeys.AvailabilityUI))
                {
                    var pp = prop[PropertyKeys.AvailabilityUI];
                    p.availabilityUI = new AvailabilityUI();
                    if (pp.ContainsKey(UIProperties.AvailabilityUICategory) && !string.IsNullOrEmpty(pp[UIProperties.AvailabilityUICategory]))
                        p.availabilityUI.category = pp[UIProperties.AvailabilityUICategory];
                    if (pp.ContainsKey(UIProperties.AvailabilityUIDescription) && !string.IsNullOrEmpty(pp[UIProperties.AvailabilityUIDescription]))
                        p.availabilityUI.description = pp[UIProperties.AvailabilityUIDescription];
                }
            }

            return p;
        }

        [NotMapped]
        public Dictionary<string, string> Properties { get; set; }

        [NotMapped]
        [JsonIgnore]
        public ECategoryType CategoryType { get { return (ECategoryType)this.CategoryId; } set { this.CategoryId = (int)value; } }

        [NotMapped]
        [JsonIgnore]
        public ECustomerType CustomerType { get { return (ECustomerType)this.CustomerTypeId; } set { this.CustomerTypeId = (int)value; } }

        [NotMapped]
        public ECreditDebitType CreditDebitType { get { return (ECreditDebitType)this.CreditDebitId; } }
    }
}

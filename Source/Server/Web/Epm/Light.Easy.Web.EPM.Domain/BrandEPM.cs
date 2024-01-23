namespace Light.Easy.Web.EPM.Domain
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Newtonsoft.Json;

    public class BrandEPM : BaseEpmModel, IHasId
    {
        private Brand brand;

        public List<ProductEPM> Products { get; set; }

        public List<OptionEPM> Options { get; set; }

        public List<HardwareEPM> Hardware { get; set; }

        public List<OptionRuleEPM> OptionRules { get; set; }

        public List<OptionGroupEPM> OptionGroups { get; set; }

        public List<OptionActionEPM> OptionActions { get; set; }

        [JsonIgnore]
        public List<PropertyType> PropertyTypes { get; set; }

        [JsonIgnore]
        public Dictionary<Type, List<IPropertyObject>> Properties { get; set; }

        public BrandEPM(Brand brand)
        {
            if (brand != null)
            {
                this.brand = brand;
                this.Id = brand.Key;
                this.Name = brand.Name;
            }
        }

        public BrandEPM Auto(
            List<OptionAction> oa,
            List<OptionRule> or)
        {
            this.OptionRules = or
                .Select(b => new OptionRuleEPM()
                {
                    OptionId = b.Option.Key,
                    TypeId = b.TypeId
                }).ToList();

            this.OptionActions = oa
                .Select(b => new OptionActionEPM()
                {
                    TargetId = b.Target.Key,
                    ActionId = b.ActionId
                }).ToList();

            this.OptionGroups = this.brand.OptionGroups.GroupBy(x => x.Id)
                .Select(b => new OptionGroupEPM()
                {
                    Brand = b.Min(x => x.Brand?.Key),
                    OptionId = b.Min(x => x.Option?.Key),
                    ProductId = b.Min(x => x.Product?.Key),
                    HardwareId = b.Min(x => x.Hardware?.Key),
                    BusinessCase = b.Min(x => x.BusinesscaseId),
                    ActivationType = b.Min(x => x.ActivationTypeId),
                    TypeId = b.Min(x => x.TypeId),
                    Options = b.Min(x => x.OptionOptionGroups?.Select(o => o.Option.Key)).ToList()
                }).ToList();

            this.Products = this.brand.Products
                .GroupBy(x => new
                {
                    productId = x.Id,
                    familyId = x.FamilyId,
                    productHardware = x.ProductHardware == null ? null : x.ProductHardware
                         .SelectMany(c => c.OptionMaps, (c, p) => new
                         {
                             options = p.Option,
                             hardwareid = c.HardwareId,
                             hardwareKey = c.Hardware?.Key,
                             mandatority = p.Mandatory,
                             optiomapsbusinessCase = p.BusinessCaseId,
                         })
                        .OrderBy(x => x.optiomapsbusinessCase)
                })
                .Select(x => new ProductEPM()
                {
                    Id = x.Min(p => p?.Key),
                    Name = x.Min(p => p.Name),
                    CatKey = x.Min(c => c.Category.Name),
                    SortFocus = x.Min(p => p.SortFocus),
                    Sort = x.Min(p => p.Sort),
                    FamilyId = x.Min(f => f.FamilyId),
                    FamilySort = x.Min(f => f.Family.Sort),
                    FamilyName = x.Min(f => f.Family.Name),
                    CustomerType = x.Min(p => p.CustomerTypeId),
                    Age = x.Min(p => p.AgeValidation),
                    ActiveStatus = (int)x.Min(p => p.ActiveStatus),
                    ActivationFee = FeeDTO.Create(x.Min(x => x.ActivationFee), EFeeType.activation),
                    MonthlyFee = FeeDTO.Create(x.Min(x => x.MonthlyFee), EFeeType.monthly),
                    BusinessCases = x.Key.productHardware == null ? new List<int>() { (int)EBusinessCase.undefined } : x.Key.productHardware
                        .Select(h => h.optiomapsbusinessCase)
                        .Distinct()
                        .ToList(),
                    ActivationType = (EActivationType)x.Min(p => p.ActivationTypeId),
                    CreditDebitType = (ECreditDebitType)x.Min(p => p.CreditDebitType),
                    Hardware = x.Key.productHardware == null ? null : x.Key.productHardware
                        .GroupBy(h => new
                        {
                            hardwareId = h.hardwareid,
                            hardwareKey = h.hardwareKey,
                            optiomapsbusnessCase = h.optiomapsbusinessCase,
                        })
                        .Select(h => new
                        {
                            id = h.Key.hardwareKey,
                            b = h.Key.optiomapsbusnessCase,
                            sl = h.Select(o => new
                            {
                                id = o.options?.Key,
                                m = Convert.ToInt32(o.mandatority),
                            }).ToList()
                        }).ToList(),
                    PropertyTypes = this.PropertyTypes,
                    PropertyValues = this.Properties[typeof(ProductProperty)].Where(y => y.ParentId == x.Min(f => f.Id)).ToList()
                }).ToList();

            this.Options = this.brand.Options
                .Select(x => new OptionEPM()
                {
                    Id = x.Key,
                    Name = x.Name,
                    FamilyName = x.Family.Name,
                    FamilySort = x.Family.Sort,
                    ActivationFee = FeeDTO.Create(x.ActivationFee, EFeeType.activation),
                    MonthlyFee = FeeDTO.Create(x.MonthlyFee, EFeeType.monthly),
                    PropertyTypes = this.PropertyTypes,
                    Sort = x.Sort,
                    Type = (EOptionType)x.Type,
                    RetailChannelId = x.RetailChannelId,
                    NotBookableWith = x.ExcludesOptions == null ? null : x.ExcludesOptions.Select(x => x.Exclude.Key).ToList(),
                    PropertyValues = this.Properties[typeof(OptionProperty)].Where(y => y.ParentId == x.Id).ToList()
                })
                .ToList();

            this.Hardware = this.brand.Hardware
                .Select(x => new HardwareEPM()
                {
                    Id = x.Key,
                    Name = x.Name,
                    Sort = x.Sort,
                    HardwareOptions = (EHardwareOptions)x.HardwareOptions,
                    ActivationFee = FeeDTO.Create(x.ActivationFee, EFeeType.activation),
                    MonthlyFee = FeeDTO.Create(x.MonthlyFee, EFeeType.monthly),
                    PropertyTypes = this.PropertyTypes,
                    PropertyValues = this.Properties[typeof(HardwareProperty)].Where(y => y.ParentId == x.Id).ToList()
                })
                .ToList();

            this.Products.ForEach(x => PropertyTreeJson.Apply(x));

            this.Options.ForEach(x => PropertyTreeJson.Apply(x));

            this.Hardware.ForEach(x => PropertyTreeJson.Apply(x));

            return this;
        }


        public object GetId() => this.Id;
    }
}

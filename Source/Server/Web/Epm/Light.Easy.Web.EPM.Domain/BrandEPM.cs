namespace Light.Easy.Web.EPM.Domain
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Dynamic;
    using System.Linq;
    using System.Text;

    public class BrandEPM 
    {
        private readonly string nameMainKey;
        private readonly string nameOptionAction;
        private readonly string nameOptionRule;
        private readonly string nameProducts;
        private readonly string nameOptionGroup;
        private readonly string nameMainPropertiesId;
        private readonly string nameMainPropertiesName;

        private Brand brand;

        [JsonIgnore]
        public List<PropertyType> PropertyTypes { get; set; }

        [JsonIgnore]
        public Dictionary<Type, List<IPropertyObject>> Properties { get; set; }

        public BrandEPM(Brand brand)
        {
            this.brand = brand;
            //for later reading from database or other structura
            this.nameMainKey = "brand";
            this.nameOptionAction = "optionActions";
            this.nameOptionRule = "optionRules";
            this.nameProducts = "products";
            this.nameOptionGroup = "optionGroups";
            this.nameMainPropertiesId = "id";
            this.nameMainPropertiesName = "name";
        }

        public dynamic Auto(
            List<OptionAction> oa,
            List<OptionRule> or)
        {
            var ord = or
                .Select(b => new
                {
                    OptionId = b.Option?.Key,
                    b.TypeId
                }).ToList();

            var oad = oa
                .Select(b => new
                {
                    TargetId = b.Target?.Key,
                    b.ActionId
                }).ToList();

            var ogd = brand.OptionGroups.GroupBy(x => x.Id)
                .Select(b => new
                {
                    brand = b.Min(x => x.Brand?.Key),
                    optionId = b.Min(x => x.Option?.Key),
                    productId = b.Min(x => x.Product?.Key),
                    hardwareId = b.Min(x => x.Hardware?.Key),
                    businessCase = b.Min(x => x.BusinesscaseId),
                    activationType = b.Min(x => x.ActivationTypeId),
                    typeId = b.Min(x => x.TypeId),
                    options = b.Min(x => x.OptionOptionGroups?.Select(o => o.Option.Key)).ToList()
                }).ToList();

            var pod = brand.Products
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
                    Sort = x.Min(p=>p.Sort),
                    FamilyId = x.Min(f => f.FamilyId),
                    FamilySort = x.Min(f => f.Family.Sort),
                    FamilyName = x.Min(f => f.Family.Name),
                    CustomerType = x.Min(p => p.CustomerTypeId),
                    Age = x.Min(p => p.AgeValidation),
                    ActiveStatus = (int) x.Min(p => p.ActiveStatus),
                    ActivationFee = FeeDTO.Create(x.Min(x => x.ActivationFee), EFeeType.activation),
                    MonthlyFee = FeeDTO.Create(x.Min(x => x.MonthlyFee), EFeeType.monthly),
                    BusinessCases = x.Key.productHardware == null ? new List<int>() { (int)EBusinessCase.undefined } : x.Key.productHardware
                        .Select(h => h.optiomapsbusinessCase)
                        .Distinct()
                        .ToList(),
                    ActivationType = (EActivationType) x.Min(p => p.ActivationTypeId),
                    CreditDebitType = (ECreditDebitType) x.Min(p => p.CreditDebitType),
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
                                m = (Convert.ToInt32(o.mandatority)),
                            }).ToList()
                        }).ToList(),
                    PropertyTypes = this.PropertyTypes,
                    PropertyValues = this.Properties[typeof(ProductProperty)].Where(y => y.ParentId == x.Min(f => f.Id)).ToList()
                }).ToList();

            List<OptionEPM> options = this.brand.Options
                .Select(x => new OptionEPM() { 
                    Id = x.Key,
                    Name = x.Name,
                    FamilyName = x.Family.Name,
                    FamilySort = x.Family.Sort,
                    ActivationFee = FeeDTO.Create(x.ActivationFee, EFeeType.activation),
                    MonthlyFee = FeeDTO.Create(x.MonthlyFee, EFeeType.monthly),
                    PropertyTypes = this.PropertyTypes,
                    Sort = x.Sort,
                    Type = (EOptionType) x.Type,
                    RetailChannelId = x.RetailChannelId,
                    NotBookableWith = x.ExcludesOptions == null ? null : x.ExcludesOptions.Select(x=>x.Exclude.Key).ToList(),
                    PropertyValues = this.Properties[typeof(OptionProperty)].Where(y => y.ParentId == x.Id).ToList()
                })
                .ToList();

            var hardware = this.brand.Hardware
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

            pod.ForEach(x => PropertyTreeJson.Apply(x));
            options.ForEach(x => PropertyTreeJson.Apply(x));
            hardware.ForEach(x => PropertyTreeJson.Apply(x));

            var dtoDynamic = new ExpandoObject() as IDictionary<string, object>;
            var childDynamic = new ExpandoObject() as IDictionary<string, object>;

            dtoDynamic.Add(this.nameMainKey, null);
            childDynamic.Add(this.nameMainPropertiesId, this.brand.Key);
            childDynamic.Add(this.nameMainPropertiesName, this.brand.Name);

            childDynamic.Add(this.nameProducts, pod);
            childDynamic.Add("options", options);
            childDynamic.Add("hardware", hardware);
            childDynamic.Add(this.nameOptionAction, oad);
            childDynamic.Add(this.nameOptionRule, ord);
            childDynamic.Add(this.nameOptionGroup, ogd);
            //childDynamic.Add(this.nameOptionGroup, ogd);

            //dtoDynamic[this.nameMainKey] = childDynamic;
            return childDynamic;
        }
    }
}

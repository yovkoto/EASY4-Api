namespace Light.Easy.Web.EPM.Domain
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using System;
    using System.Collections.Generic;
    using System.Dynamic;
    using System.Linq;
    using System.Text;

    public class BrandEPM
    {

        private readonly string brandName;
        private readonly string brandKey;
        private readonly string nameMainKey;
        private readonly string nameOptionAction;
        private readonly string nameOptionRule;
        private readonly string nameProducts;
        private readonly string nameOptionGroup;
        private readonly string nameMainPropertiesId;
        private readonly string nameMainPropertiesName;

        List<PropertyType> propertyTypes;
        List<ProductProperty> productProperties;

        public BrandEPM(int brandId, 
            string brandKey, 
            string brandName,
            List<PropertyType> propertyTypes,
            List<ProductProperty> productProperties)
        {
            this.propertyTypes = propertyTypes;
            this.productProperties = productProperties;

            this.brandName = brandName;
            this.brandKey = brandKey;
            //for later reading from database or other structura
            this.nameMainKey = "brand";
            this.nameOptionAction = "optionAtions";
            this.nameOptionRule = "optionRules";
            this.nameProducts = "products";
            this.nameOptionGroup = "optionGroup";
            this.nameMainPropertiesId = "id";
            this.nameMainPropertiesName = "name";
        }

        public dynamic Auto(
            List<OptionAction> oa,
            List<OptionRule> or,
            Brand og,
            Brand b)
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

            var ogd = og.OptionGroups.GroupBy(x => x.Id)
                .Select(b => new
                {
                    brand = b.Min(x => x.Brand?.Key),
                    optionId = b.Min(x => x.Option?.Key),
                    productId = b.Min(x => x.Product?.Key),
                    hardwareId = b.Min(x => x.Hardware?.Key),
                    businessCase = b.Min(x => x.BusinesscaseId),
                    activationType = b.Min(x => x.ActivationTypeId),
                    typeId = b.Min(x => x.TypeId),
                    options = b.Min(x => x.OptionGroupOptions?.Select(o => o.Option.Key)).ToList()
                }).ToList();

            var pod = b.Products
                .GroupBy(x => new
                {
                    productId = x.Id,
                    familyId = x.FamilyId,
                    producthardware = x.ProductHardware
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
                    CatKey = x.Min(c => c.Category?.Key),
                    FamilyId = x.Min(f => f.FamilyId),
                    FamilySort = x.Min(f => f.Family.Sort),
                    FamilyName = x.Min(f => f.Family.Name),
                    CustomerType = x.Min(p => p.CustomerTypeId),
                    Age = x.Min(p => p.AgeValidation),
                    ActivationFee = FeeDTO.Create(x.Min(x => x.ActivationFee)),
                    MonthlyFee = FeeDTO.Create(x.Min(x => x.MonthlyFee)),
                    BusinessCases = x.Key.producthardware
                        .Select(h => h.optiomapsbusinessCase)
                        .Distinct()
                        .ToList(),
                    ActivationType = (EActivationType) x.Min(p => p.ActivationTypeId),
                    CreditDebitType = (ECreditDebitType) x.Min(p => p.CreditDebitType),
                    Hardware = x.Key.producthardware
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
                    PropertyTypes = this.propertyTypes,
                    PropertyValues = this.productProperties.Where(y => y.ProductId == x.Min(f => f.Id)).ToList()
                }).ToList();

            pod.ForEach(x => PropertyTreeJson.Apply(x));

            var dtoDynamic = new ExpandoObject() as IDictionary<string, object>;
            var childDynamic = new ExpandoObject() as IDictionary<string, object>;

            dtoDynamic.Add(this.nameMainKey, null);
            childDynamic.Add(this.nameMainPropertiesId, this.brandKey);
            childDynamic.Add(this.nameMainPropertiesName, this.brandName);

            childDynamic.Add(this.nameProducts, pod);
            childDynamic.Add(this.nameOptionAction, oad);
            childDynamic.Add(this.nameOptionRule, ord);
            childDynamic.Add(this.nameOptionGroup, ogd);

            dtoDynamic[this.nameMainKey] = childDynamic;
            return dtoDynamic;
        }
    }
}

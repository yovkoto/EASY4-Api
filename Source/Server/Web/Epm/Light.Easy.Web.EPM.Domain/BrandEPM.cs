namespace Light.Easy.Web.EPM.Domain
{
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
        public BrandEPM(int brandId, string brandKey, string brandName)
        {
            this.brandName = brandName;
            this.brandKey = brandKey;
            //for later reading from database or other structura
            this.nameMainKey = "Brand";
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
            List<dynamic> og,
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

            var ogd = og
               .Select(x => (x as Tuple<string, string, string, string, int?, int?, int?, Tuple<string>>))
                .GroupBy(x => new
                {
                    brand = x.Item1,
                    product = x.Item2,
                    hardware = x.Item3,
                    option = x.Item4,
                    businesscaseId = x.Item5,
                    ativationType = x.Item6,
                    typeId = x.Item7
                })
               .Select(x => new
               {
                   brand = x.Key.brand,
                   productId = x.Key.product ?? "null",
                   hardwareId = x.Key.hardware ?? "null",
                   optionId = x.Key.option ?? "null",
                   businessCase = x.Key.businesscaseId,
                   activationType = x.Key.ativationType,
                   typeId = x.Key.typeId,
                   options = x.Select(o => o.Rest.Item1)
               })
               .ToList();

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
                             optiomapsbusnessCase = p.BusinessCaseId,
                         })
                        .OrderBy(x => x.optiomapsbusnessCase)
                })
                .Select(x => new
                {
                    id = x.Min(p => p?.Key),
                    name = x.Min(p => p.Name),
                    catKey = x.Min(c => c.Category?.Key),
                    familyId = x.Min(f => f.FamilyId),
                    familySort = x.Min(f => f.Family.Sort),
                    familyName = x.Min(f => f.Family.Name),
                    customerType = x.Min(p => p.CustomerTypeId),
                    age = x.Min(p => p.AgeValidation),
                    activationFee = x.Min(x => x.ActivationFee),
                    monthlyFee = x.Min(x => x.MonthlyFee),
                    businessCases = x.Key.producthardware
                        .Select(h => h.optiomapsbusnessCase)
                        .Distinct(),
                    activationType = x.Min(p => p.ActivationTypeId),
                    creditDebitType = x.Min(p => p.CreditDebitType),
                    hardware = x.Key.producthardware
                        .GroupBy(h => new
                        {
                            hardwareid = h.hardwareid,
                            hardwareKey = h.hardwareKey,
                            optiomapsbusnessCase = h.optiomapsbusnessCase,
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
                        }).ToList()
                }).ToList();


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

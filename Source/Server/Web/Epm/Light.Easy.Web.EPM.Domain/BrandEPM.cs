namespace Light.Easy.Web.EPM.Domain
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using System;
    using System.Collections.Generic;
    using System.Dynamic;
    using System.Linq;
    using System.Text;

    public class MainProperties
    {
        public string id { get; set; }
        public string name { get; set; }
    }

    public class BrandEPM
    {

        private class MainProperties
        {
            public string id { get; set; }
            public string name { get; set; }
        }

        BrandDTO dto;
        int id;
        string key;
        string mainkey;
        string nameOptionAction;
        string nameOptionRule;
        string nameHardware;
        string nameProducts;
        string nameOptionGroup;

        public BrandEPM(int id, string key, BrandDTO dto)
        {
            this.dto = dto;
            this.id = id;
            this.key = key;
            this.mainkey = nameof(Brand);
            this.nameOptionAction = "optionAtions";
            this.nameOptionRule = "optionRules";
            this.nameHardware = "hardware";
            this.nameProducts = "products";
            this.nameOptionGroup = "optionGroup";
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
                .Select(x => (x as Tuple<string, string, string, string, int?, int?, string>))
                .GroupBy(x => new
                {
                    brand = x.Item1,
                    product = x.Item2,
                    hardware = x.Item3,
                    option = x.Item4,
                    businesscaseId = x.Item5,
                    ativationType = x.Item6
                })
               .Select(x => new
               {
                   brand = x.Key.brand,
                   productId = x.Key.product ?? "null",
                   hardwareId = x.Key.hardware ?? "null",
                   optionId = x.Key.option ?? "null",
                   businessCase = x.Key.businesscaseId,
                   activationType = x.Key.ativationType,
                   options = x.Select(o => o.Item7)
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

            dtoDynamic.Add(mainkey, null);
            childDynamic.Add(nameof(MainProperties.id), this.key);
            childDynamic.Add(nameof(MainProperties.name), this.dto.Name);

            childDynamic.Add(this.nameProducts, pod);
            childDynamic.Add(this.nameOptionAction, oad);
            childDynamic.Add(this.nameOptionRule, ord);
            childDynamic.Add(this.nameOptionGroup, ogd);

            dtoDynamic[mainkey] = childDynamic;
            return dtoDynamic;
        }
    }
}

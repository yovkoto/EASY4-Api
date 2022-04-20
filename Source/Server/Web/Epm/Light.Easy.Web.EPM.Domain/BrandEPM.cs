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
        }

        public dynamic Auto(
            List<OptionAction> oa,
            List<OptionRule> or,
            Brand b)
        {

            var ord = or
            .Select(b => new
            {
                OptionId = b.Option.Key,
                b.TypeId
            }).ToList();

            var oad = oa
            .Select(b => new
            {
                TargetId = b.Target.Key,
                b.ActionId
            }).ToList();


            var pod = b.Products
                .GroupBy(x => new
                {
                    productId = x.Id,
                    familyId = x.FamilyId,
                })
                .Select(x => new
                {
                    id = x.Min(x => x.Key),
                    name = x.Min(x => x.Name),
                    familyId = x.Min(f => f.FamilyId),
                    familySort = x.Min(f => f.Family.Sort),
                    familyName = x.Min(f => f.Family.Name),
                    hardware = x.Min(h => h.ProductHardware)
                     .SelectMany(c => c.OptionMaps, (c, p) => new
                     {
                         options = p.Option,
                         hardwareid = c.HardwareId,
                         hardwareKey = c.Hardware.Key,
                         ultracard = c.UltraCard,
                         mandatority = p.Mandatory,
                         optiomapsbusnessCase = p.BusinessCaseId,
                     })
                     .OrderBy(x => x.optiomapsbusnessCase)

                    .GroupBy(h => new
                    {
                        hardwareid = h.hardwareid,
                        hardwareKey = h.hardwareKey,
                        ultracard = h.ultracard,
                        optiomapsbusnessCase = h.optiomapsbusnessCase,

                    })
                           .Select(h => new
                           {
                               id = h.Key.hardwareKey,
                               b = h.Key.optiomapsbusnessCase,
                               u = h.Key.ultracard,
                               sl = h
                               .Select(o => new
                               {
                                   id = o.options.Key,
                                   m = (Convert.ToInt32(o.mandatority)),
                               }).ToList()
                           }).ToList()
                }).ToList();


            var dtoDynamic = new ExpandoObject() as IDictionary<string, object>;
            var childDynamic = new ExpandoObject() as IDictionary<string, object>;

            dtoDynamic.Add(mainkey, null);
            childDynamic.Add(nameof(MainProperties.id), this.key);
            childDynamic.Add(nameof(MainProperties.name), this.dto.Name);
            childDynamic.Add(this.nameOptionAction, oad);
            childDynamic.Add(this.nameOptionRule, ord);
            childDynamic.Add(this.nameProducts, pod);
            dtoDynamic[mainkey] = childDynamic;
            return dtoDynamic;
        }
    }
}

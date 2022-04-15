namespace Light.Easy.Web.EPM.Domain
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using System;
    using System.Collections.Generic;
    using System.Dynamic;
    using System.Text;

    public class MainProperties
    {
        public string id { get; set; }
        public string name { get; set; }
    }

    public class BrandEPM
    {
        BrandDTO dto;
        int id;
        string key;
        string mainkey;
        string nameTblAction;
        string nameTblRule;

        public BrandEPM(int id, string key, BrandDTO dto)
        {
            this.dto = dto;
            this.id = id;
            this.key = key;
            this.mainkey = nameof(Brand);
            this.nameTblAction = "optionAtions"; //nameof(BrandDTO.OptionRules);
            this.nameTblRule = "optionRules"; //nameof(BrandDTO.OptionRules);
        }

        public dynamic Auto(
            List<OptionAction> oa,
            List<OptionRule> or)
        {
            var ord = or
             .ConvertAll(b => new
             {
                 OptionId = b.Option.Key,
                 b.TypeId
             });

            var oad = oa
            .ConvertAll(b => new
            {
                TargetId = b.Target.Key,
                b.ActionId
            });
            var dtoDynamic = new ExpandoObject() as IDictionary<string, object>;
            var childDynamic = new ExpandoObject() as IDictionary<string, object>;
            dtoDynamic.Add(mainkey, null);
            childDynamic.Add(nameof(MainProperties.id), this.key);
            childDynamic.Add(nameof(MainProperties.name), this.dto.Name);
            childDynamic.Add(this.nameTblAction, oad);
            childDynamic.Add(this.nameTblRule, ord);
            dtoDynamic[mainkey] = childDynamic;
            return dtoDynamic;
        }
    }
}

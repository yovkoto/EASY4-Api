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

        public BrandEPM(int id, string key, BrandDTO dto)
        {
            this.dto = dto;
            this.id = id;
            this.key = key;
            this.mainkey = nameof(Brand);
            this.nameOptionAction = "optionAtions";
            this.nameOptionRule = "optionRules";
            this.nameHardware = "hardwares";
        }

        public dynamic Auto(
            List<OptionAction> oa,
            List<OptionRule> or,
            List<dynamic> pho)
            //List<Tuple<int, bool?, string, string, int?>> pho)
        {

            var ord = or
            .Select(b => new
            {
                OptionId = b.Option.Key,
                b.TypeId
            });

            var oad = oa
            .Select(b => new
            {
                TargetId = b.Target.Key,
                b.ActionId
            });

            var phod = pho
                .Select(x => (x as Tuple<int, bool?, string, string, int?>))
                .GroupBy(x => new
                {
                    id = x.Item3,
                    b = x.Item1,
                    u = x.Item5,
                    m = x.Item2
                })
                .Select(x => new
                {
                    id = x.Key.id,
                    b = x.Key.b,
                    u = x.Key.u,
                    sl = x.Select(s => new
                    {
                        id = s.Item4,
                        m = (Convert.ToInt32(s.Item2)),
                    }).ToList()
                })
                //.OrderBy(x => x.id)
                //    .ThenBy(x => x.b)
                .ToList();

            var dtoDynamic = new ExpandoObject() as IDictionary<string, object>;
            var childDynamic = new ExpandoObject() as IDictionary<string, object>;

            dtoDynamic.Add(mainkey, null);
            childDynamic.Add(nameof(MainProperties.id), this.key);
            childDynamic.Add(nameof(MainProperties.name), this.dto.Name);
            childDynamic.Add(this.nameOptionAction, oad);
            childDynamic.Add(this.nameOptionRule, ord);
            childDynamic.Add(this.nameHardware, phod);
            dtoDynamic[mainkey] = childDynamic;
            return dtoDynamic;
        }
    }
}

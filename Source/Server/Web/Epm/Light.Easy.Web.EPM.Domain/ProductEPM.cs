namespace Light.Easy.Web.EPM.Domain
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using System;
    using System.Collections.Generic;
    using System.Dynamic;
    using System.Text;
    using System.Linq;

    public class ProductEPM : ProductDTO
    {

        public ProductEPM() {
        }

        public ProductEPM Auto(
            List<PropertyType> maps,
            List<ProductProperty> values)
        {
            var ui = maps.Where(x => x.Name == "UI").First();

            var d = new ExpandoObject() as IDictionary<string, object>;

            this.Apply(ref d, ui, maps, values);

            this.Ui = d;

            return this; //this.dto;
        }

        private void Apply(
            ref IDictionary<string, object> target,
            PropertyType current,
            List<PropertyType> maps,
            List<ProductProperty> values)
        {
            var children = maps.Where(x => x.ParentId == current.Id).ToList();
            var value = values.Where(x => x.PropertyId == current.Id).FirstOrDefault();
            if (children.Count > 0)
            {
                foreach (var c in children)
                {
                    var next = new ExpandoObject() as IDictionary<string, object>;

                    var cc = maps.Where(x => x.ParentId == c.Id).ToList();

                    if (cc.Count == 0) // no chidren anymore so add as dummy
                        next.Add(c.Name, null);

                    this.Apply(ref next, c, maps, values);

                    if (cc.Count > 0) // has children so add it as object
                        target.Add(c.Name, next);
                    else // take it from the current object
                        target.Add(next.First().Key, next.First().Value);
                }
            }
            else
            {
                if (target.ContainsKey(current.Name))
                    target[current.Name] = value == null ? null : value.Value;
                else
                    target.Add(current.Name, value == null ? null : value.Value);
            }
        }
    }
}

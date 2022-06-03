namespace Light.Easy.Web.EPM.Domain
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Domain.Data.DTO;
    using System;
    using System.Collections.Generic;
    using System.Dynamic;
    using System.Text;
    using System.Linq;
    using Newtonsoft.Json;
    using Light.Easy.Domain.Common.Utils;
    using Newtonsoft.Json.Linq;

    public class ProductEPM : ProductDTO, IWithDynamicProperties
    {
        [PropertyTree(Path = "root/product/dynamic/ui")]
        public dynamic Ui { get; set; }

        [PropertyTree(Path = "root/product/dynamic/ui")]
        public dynamic Booking { get; set; }

        public string CatKey { get; set; }

        public int? FamilySort { get; set; }

        public string FamilyName { get; set; }

        public int CustomerType { get; set; }

        public string Age { get; set; }

        public new List<int> BusinessCases { get; set; }

        public new dynamic Hardware { get; set; }

        [JsonIgnore]
        public List<PropertyType> PropertyTypes { get; set; }

        [JsonIgnore]
        public List<ProductProperty> PropertyValues { get; set; }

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

    public interface IWithDynamicProperties
    {
        List<PropertyType> PropertyTypes { get; set; }

        List<ProductProperty> PropertyValues { get; set; }
    }

    public class PropertyTreeAttribute : Attribute
    {
        public string Path { get; set; }
    }

    public class PropertyTreeJson
    {
        public static object Apply(object target)
        {
            var props = target.GetType().GetProperties().Where(
                prop => Attribute.IsDefined(prop, typeof(PropertyTreeAttribute)));

            var pr = ((ProductEPM)target);
            System.Diagnostics.Trace.WriteLine("Apply " + pr.Id + "+++++++++++++++++++++++++++++++++++++++++++++++");

            foreach (var p in props)
            {
                var attr = AttributeHelper.GetPropertyAttribute<ProductEPM, PropertyTreeAttribute>(p.Name);

                p.SetValue(target, Auto(target as IWithDynamicProperties, attr.Path));
            }

            return target;
        }

        static dynamic Auto(IWithDynamicProperties item, string path)
        {
            var dyn = item.PropertyTypes.Where(x => x.Name.ToLower() == path.ToLower()).FirstOrDefault();

            if (dyn == null)
                return null;

            var d = new ExpandoObject() as IDictionary<string, object>;

            Apply(ref d, dyn, item.PropertyTypes, item.PropertyValues);

            return d;
        }

        private static void Apply(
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

                    System.Diagnostics.Trace.WriteLine("add " + c.Name + " by " + c.Id + "->" + current.Id);

                    Apply(ref next, c, maps, values);

                    if (cc.Count > 0) // has children so add it as object
                        target.Add(c.Name, next);
                    else // take it from the current object
                        target.Add(next.First().Key, next.First().Value);
                }
            }
            else
            {
                //if (target.ContainsKey(current.Name))
                //    target[current.Name] = value == null ? null : value.Value;
                //else
                //    target.Add(current.Name, value == null ? null : value.Value);
                if(value != null && value.Value != null && !target.ContainsKey(current.Name))
                    target.Add(current.Name, value.Value);
            }
        }
    }
}

namespace Light.Easy.Web.EPM.Domain
{
    using System;
    using System.Collections.Generic;
    using System.Dynamic;
    using System.Linq;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data;
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels;
    using Newtonsoft.Json;

    public class ProductEPM : BaseEpmFeeFamilyModel, IWithDynamicProperties
    {
        [PropertyTree(Path = "root/product/ui")]
        public dynamic Ui { get; set; }

        [PropertyTree(Path = "root/product/other")]
        public dynamic Other { get; set; }

        [PropertyTree(Path = "root/product/ordering")]
        public dynamic Booking { get; set; }

        public string CatKey { get; set; }

        public int? Sort { get; set; }

        public int? SortFocus { get; set; }

        public int? FamilyId { get; set; }

        public int CustomerType { get; set; }

        public string Runtime { get; set; }

        public string Age { get; set; }

        public int ActiveStatus { get; set; }

        public List<int> BusinessCases { get; set; }

        public EActivationType ActivationType { get; set; }

        public ECreditDebitType CreditDebitType { get; set; }

        public dynamic Hardware { get; set; }

        [JsonIgnore]
        public List<PropertyType> PropertyTypes { get; set; }

        [JsonIgnore]
        public List<IPropertyObject> PropertyValues { get; set; }

        public ProductEPM()
        {
        }

        public ProductEPM Auto(
            List<PropertyType> maps,
            List<ProductProperty> values)
        {
            var ui = maps.Where(x => x.Name == "UI").First();

            var d = new ExpandoObject() as IDictionary<string, object>;

            this.Apply(ref d, ui, maps, values);

            this.Ui = d;

            return this; // this.dto;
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
                    {
                        next.Add(c.Name, null);
                    }

                    this.Apply(ref next, c, maps, values);

                    if (cc.Count > 0) // has children so add it as object
                    {
                        target.Add(c.Name, next);
                    }
                    else // take it from the current object
                    {
                        target.Add(next.First().Key, next.First().Value);
                    }
                }
            }
            else
            {
                if (target.ContainsKey(current.Name))
                {
                    target[current.Name] = value == null ? null : value.Value;
                }
                else
                {
                    target.Add(current.Name, value == null ? null : value.Value);
                }
            }
        }
    }

    public interface IWithDynamicProperties
    {
        List<PropertyType> PropertyTypes { get; set; }

        List<IPropertyObject> PropertyValues { get; set; }
    }

    public class PropertyTreeAttribute : Attribute
    {
        public string Path { get; set; }
    }

    /// <summary>
    /// used for export brands prep config
    /// </summary>
    public class ActivationProductSubJson 
    {
        public string Id { get; set; }

        [JsonProperty(PropertyName = "b")]
        public EBusinessCase BusinessCase { get; set; }

        [JsonProperty(PropertyName = "u")]
        public int Ultracard { get; set; }

        [JsonProperty(PropertyName = "sl")]
        public List<ActivationProductSubServiceJson> Services { get; set; }
    }

    public class ActivationProductSubServiceJson
    {
        [JsonProperty(PropertyName = "id")]
        public string Service_id { get; set; }

        [JsonProperty(PropertyName = "m", NullValueHandling = NullValueHandling.Ignore)]
        public int? Mandatory { get; set; }

        [JsonProperty(PropertyName = "f", NullValueHandling = NullValueHandling.Ignore)]
        public Fee Fee { get; set; }

        [JsonProperty(PropertyName = "act")]
        public int ActivationType { get; set; }
    }

    public class PropertyTreeJson
    {
        public static object Apply(object target)
        {
            var props = target.GetType().GetProperties().Where(
                prop => Attribute.IsDefined(prop, typeof(PropertyTreeAttribute)));

            // var pr = ((ProductEPM)target);
            // System.Diagnostics.Trace.WriteLine("Apply " + pr.Id + "+++++++++++++++++++++++++++++++++++++++++++++++");
            foreach (var p in props)
            {
                PropertyTreeAttribute attr = null;

                if (target.GetType() == typeof(ProductEPM))
                {
                    attr = AttributeHelper.GetPropertyAttribute<ProductEPM, PropertyTreeAttribute>(p.Name);
                }
                else if (target.GetType() == typeof(OptionEPM))
                {
                    attr = AttributeHelper.GetPropertyAttribute<OptionEPM, PropertyTreeAttribute>(p.Name);
                }
                else if (target.GetType() == typeof(HardwareEPM))
                {
                    attr = AttributeHelper.GetPropertyAttribute<HardwareEPM, PropertyTreeAttribute>(p.Name);
                }

                if (attr != null)
                {
                    p.SetValue(target, Auto(target as IWithDynamicProperties, attr.Path));
                }
            }

            return target;
        }

        static dynamic Auto(IWithDynamicProperties item, string path)
        {
            var dyn = PropertyTreeJson.FindType(item.PropertyTypes, item.PropertyTypes, path); // item.PropertyTypes.Where(x => x.Name.ToLower() == path.ToLower()).FirstOrDefault();

            if (dyn == null)
            {
                return null;
            }

            var d = new ExpandoObject() as IDictionary<string, object>;

            Apply(ref d, dyn, item.PropertyTypes, item.PropertyValues);

            return d;
        }

        private static PropertyType FindType(List<PropertyType> all, List<PropertyType> props, string path)
        {
            var sa = path.Split(Defaults.DefaultUrlSeparator[0]).ToList();

            var first = props.Where(x => x.Name.ToLower() == sa[0].ToLower()).FirstOrDefault();

            if (sa.Count == 1)
            {
                return first;
            }
            else
            {
                var next = all.Where(x => x.ParentId == first.Id).ToList();
                return PropertyTreeJson.FindType(all, next, string.Join(Defaults.DefaultUrlSeparator, sa.Skip(1)));
            }
        }

        private static void Apply(
            ref IDictionary<string, object> target,
            PropertyType current,
            List<PropertyType> maps,
            List<IPropertyObject> values)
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
                    {
                        next.Add(c.Name, null);
                    }

                    System.Diagnostics.Trace.WriteLine("add " + c.Name + " by " + c.Id + "->" + current.Id);

                    Apply(ref next, c, maps, values);

                    if (cc.Count > 0) // has children so add it as object
                    {
                        target.Add(c.Name, next);
                    }
                    else // take it from the current object
                    {
                        // only if present
                        if (next.Count > 0 && next.First().Value != null)
                        {
                            target.Add(next.First().Key, next.First().Value);
                        }
                    }
                }
            }
            else
            {
                if (target.ContainsKey(current.Name))
                {
                    // remove the item so thers no empty null objects in json
                    if (value == null)
                    {
                        target.Remove(current.Name);
                    }
                    else
                    {
                        target[current.Name] = value.Value;
                    }
                }
                else
                {
                    target.Add(current.Name, value == null ? null : value.Value);
                }

                // if(value != null && value.Value != null && !target.ContainsKey(current.Name))
                //    target.Add(current.Name, value.Value);
            }
        }
    }
}

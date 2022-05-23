namespace Light.Easy.Web.EPM.BusinessLogic
{
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Linq;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Web.EPM.Domain;
    using Light.Easy.Domain.Data;
    using System.Dynamic;
    using Light.Easy.Domain.Common.Utils;

    //public class ProductSerializerConverter : JsonConverter
    //{
    //    private readonly Type[] _types;

    //    public ProductSerializerConverter(params Type[] types)
    //    {
    //        _types = types;
    //    }

    //    public override bool CanConvert(Type objectType)
    //    {
    //        return _types.Any(t => t == objectType);
    //    }

    //    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    //    {
    //        throw new Exception("not supported");
    //    }

    //    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    //    {
    //        if (!(value is IWithDynamicProperties))
    //            return;

    //        var props = value.GetType().GetProperties().Where(
    //            prop => Attribute.IsDefined(prop, typeof(PropertyTreeAttribute)));

    //        foreach (var p in props)
    //        {
    //            var attr = AttributeHelper.GetAttribute<ProductEPM, PropertyTreeAttribute>();
    //            p.SetValue(value, this.Auto(value as ProductEPM, attr.Path));
    //        }
    //    }

    //    public dynamic Auto(ProductEPM item, 
    //        string path)
    //    {
    //        var ui = item.PropertyTypes.Where(x => x.Name.ToLower() == path.ToLower()).First();

    //        var d = new ExpandoObject() as IDictionary<string, object>;

    //        this.Apply(ref d, ui, item.PropertyTypes, item.PropertyValues);

    //        return d;
    //    }

    //    private void Apply(
    //        ref IDictionary<string, object> target,
    //        PropertyType current,
    //        List<PropertyType> maps,
    //        List<ProductProperty> values)
    //    {
    //        var children = maps.Where(x => x.ParentId == current.Id).ToList();
    //        var value = values.Where(x => x.PropertyId == current.Id).FirstOrDefault();
    //        if (children.Count > 0)
    //        {
    //            foreach (var c in children)
    //            {
    //                var next = new ExpandoObject() as IDictionary<string, object>;

    //                var cc = maps.Where(x => x.ParentId == c.Id).ToList();

    //                if (cc.Count == 0) // no chidren anymore so add as dummy
    //                    next.Add(c.Name, null);

    //                this.Apply(ref next, c, maps, values);

    //                if (cc.Count > 0) // has children so add it as object
    //                    target.Add(c.Name, next);
    //                else // take it from the current object
    //                    target.Add(next.First().Key, next.First().Value);
    //            }
    //        }
    //        else
    //        {
    //            if (target.ContainsKey(current.Name))
    //                target[current.Name] = value == null ? null : value.Value;
    //            else
    //                target.Add(current.Name, value == null ? null : value.Value);
    //        }
    //    }
    //}
}

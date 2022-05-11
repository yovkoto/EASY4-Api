namespace Light.Easy.Web.EPM.BusinessLogic
{
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Linq;
    using Light.Easy.Domain.Data.DTO;

    public class ProductJsonConverter : JsonConverter
    {
        private readonly Type[] _types;

        ProductDTO current;

        public ProductJsonConverter(params Type[] types)
        {
            _types = types;
        }

        public override bool CanConvert(Type objectType)
        {
            return _types.Any(t => t == objectType);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            throw new Exception("not supported");
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            var props = value.GetType().GetProperties().Where(
                prop => Attribute.IsDefined(prop, typeof(PropertyTreeAttribute)));
        }
    }
}

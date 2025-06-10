using Light.Easy.Scim.Domain.Classes.DTO.External.Responses;

namespace Light.Easy.Scim.Domain.Enumerations
{
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;
    using System.Runtime.Serialization;
    using System.Xml.Serialization;

    [JsonConverter(typeof(StringEnumConverter))]
    public enum ProductCategories
    {
        [EnumMember(Value = ProductCategoryDiscriminatorValues.Scim)]
        [XmlEnum(ProductCategoryDiscriminatorValues.Scim)]
        Scim,

        [EnumMember(Value = ProductCategoryDiscriminatorValues.DSL)]
        [XmlEnum(ProductCategoryDiscriminatorValues.DSL)]
        Dsl
    }
}

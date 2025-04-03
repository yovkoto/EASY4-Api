using Light.Easy.Fibre.Domain.Classes.DTO.External.Responses;

namespace Light.Easy.Fibre.Domain.Enumerations
{
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;
    using System.Runtime.Serialization;
    using System.Xml.Serialization;

    [JsonConverter(typeof(StringEnumConverter))]
    public enum ProductCategories
    {
        [EnumMember(Value = ProductCategoryDiscriminatorValues.Fibre)]
        [XmlEnum(ProductCategoryDiscriminatorValues.Fibre)]
        Fibre,

        [EnumMember(Value = ProductCategoryDiscriminatorValues.DSL)]
        [XmlEnum(ProductCategoryDiscriminatorValues.DSL)]
        Dsl
    }
}

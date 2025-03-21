namespace Light.Easy.Fibre.Domain.Enumerations
{
    //MS 19.03.2025: There is a Swagger issue when using the product category enumeration
    //directly. Swagger only offers the XML/Json string values (e.g., FIB, DSL),
    //however, the supported values are the ToString() equivalents (Fibre, Dsl).
    //The current workaround is a separate enum;
    //
    //Should newer versions of Swagger offer the correct values, delete one of the enums.
    public enum Brands
    {
        Fibre = ProductCategories.Fibre,
        Dsl = ProductCategories.Dsl
    }
}

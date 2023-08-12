namespace Light.Easy.Domain.Shared.Utils
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    public static class PropertyKeys
    {
        public static string Product = "product";
        public static string ProductUI = "product_ui";
        public static string AvailabilityUI = "availability_ui";
        public static string ProductXML = "xml";

        public static Dictionary<string, Dictionary<string, string>> EmptyProductUI => new Dictionary<string, Dictionary<string, string>>()
                {
                    {
                        ProductUI,
                        new Dictionary<string, string>()
                        {
                            { UIProperties.UIName, string.Empty },
                            { UIProperties.UITooltip, string.Empty },
                            { UIProperties.UIBlister, string.Empty },
                            { UIProperties.UIExtra, string.Empty }
                        }
                    }
                };

        public static Dictionary<string, string> GetPropertySet(
            this Dictionary<string, Dictionary<string, string>> source,
            string key)
        {
            if (source != null && source.ContainsKey(key))
                return source[key];

            return null;
        }

        public static Dictionary<string, Dictionary<string, string>> Parse(this string data) => 
            JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, string>>>(data);
    }

    public static class UIProperties
    {
        public static string UIName = "ui_name";
        public static string UITooltip = "ui_tooltip";
        public static string UIBlister = "ui_blister";
        public static string UIExtra = "ui_extra";
        public static string AvailabilityUICategory = "category";
        public static string AvailabilityUIDescription = "description";
        public static string IproductOfferingCode = "i_product_offeringCode";
        public static string IproductOfferingName = "i_productOfferingName";
        public static string IPriceName = "i_priceName";
        public static string IPpriceType = "i_priceType";
    }
}

namespace Light.Easy.Osf.Domain.JsonExportModels.Cable
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    public partial class CableExportCatalogResponseModel
    {
        [JsonProperty("ExportCatalogResponse")]
        public ExportCatalogResponse ExportCatalogResponse { get; set; }
    }

    public partial class ExportCatalogResponse
    {
        [JsonProperty("versions")]
        public IEnumerable<Version> Versions { get; set; }

        [JsonProperty("categories")]
        public IEnumerable<Category> Categories { get; set; }

        [JsonProperty("products")]
        public IEnumerable<Product> Products { get; set; }
    }

    public partial class Category
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("is_family")]
        public bool IsFamily { get; set; }

        [JsonProperty("is_anchor")]
        public bool IsAnchor { get; set; }

        [JsonProperty("mutually_exclusive")]
        public bool MutuallyExclusive { get; set; }

        [JsonProperty("category_tree")]
        public string CategoryTree { get; set; }

        [JsonProperty("hide_not_selected_products")]
        public bool HideNotSelectedProducts { get; set; }

        [JsonProperty("stack")]
        [JsonConverter(typeof(StackConverter))]
        public Stack Stack { get; set; }

        [JsonProperty("product_list")]
        public string[] ProductList { get; set; }

        [JsonProperty("family_category_sorting", NullValueHandling = NullValueHandling.Ignore)]
        public long? FamilyCategorySorting { get; set; }
    }

    public partial class Product
    {
        [JsonProperty("attribute_set")]
        [JsonConverter(typeof(AttributeSetConverter))]
        public AttributeSet AttributeSet { get; set; }

        [JsonProperty("sku")]
        public string Sku { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("package_type_id")]
        [JsonConverter(typeof(PackageTypeIdConverter))]
        public PackageTypeId PackageTypeId { get; set; }

        [JsonProperty("package_subtype_id")]
        [JsonConverter(typeof(PackageSubtypeIdConverter))]
        public PackageSubtypeId PackageSubtypeId { get; set; }

        [JsonProperty("vat")]
        [JsonConverter(typeof(VatUnionConverter))]
        public VatUnion Vat { get; set; }

        [JsonProperty("status")]
        [JsonConverter(typeof(StatusConverter))]
        public Status Status { get; set; }

        [JsonProperty("product_visibility", NullValueHandling = NullValueHandling.Ignore)]
        public string ProductVisibility { get; set; }

        [JsonProperty("maf", NullValueHandling = NullValueHandling.Ignore)]
        public double? Maf { get; set; }

        [JsonProperty("price", NullValueHandling = NullValueHandling.Ignore)]
        public double? Price { get; set; }

        [JsonProperty("initial_selectable", NullValueHandling = NullValueHandling.Ignore)]
        public long? InitialSelectable { get; set; }

        [JsonProperty("ident_needed")]
        public bool IdentNeeded { get; set; }

        [JsonProperty("display_name_inventory", NullValueHandling = NullValueHandling.Ignore)]
        public string DisplayNameInventory { get; set; }

        [JsonProperty("display_name_configurator", NullValueHandling = NullValueHandling.Ignore)]
        public string DisplayNameConfigurator { get; set; }

        [JsonProperty("display_name_cart", NullValueHandling = NullValueHandling.Ignore)]
        public string DisplayNameCart { get; set; }

        [JsonProperty("display_name_communication", NullValueHandling = NullValueHandling.Ignore)]
        public string DisplayNameCommunication { get; set; }

        [JsonProperty("lifecycle_status")]
        [JsonConverter(typeof(LifecycleStatusConverter))]
        public LifecycleStatus LifecycleStatus { get; set; }

        [JsonProperty("dtc_restrict_ind")]
        public bool DtcRestrictInd { get; set; }

        [JsonProperty("ask_confirmation_first")]
        public bool AskConfirmationFirst { get; set; }

        [JsonProperty("preselect")]
        public bool Preselect { get; set; }

        [JsonProperty("use_service_value")]
        public bool UseServiceValue { get; set; }

        [JsonProperty("sim_only")]
        public bool SimOnly { get; set; }

        [JsonProperty("channel")]
        [JsonConverter(typeof(ChannelConverter))]
        public Channel Channel { get; set; }

        [JsonProperty("available_stock_ind")]
        public bool AvailableStockInd { get; set; }

        [JsonProperty("hwi_indicator")]
        public bool HwiIndicator { get; set; }

        [JsonProperty("checkout_product")]
        public bool CheckoutProduct { get; set; }

        [JsonProperty("pre_ordering")]
        public bool PreOrdering { get; set; }

        [JsonProperty("prepaid")]
        public bool Prepaid { get; set; }

        [JsonProperty("display_price_repeated", NullValueHandling = NullValueHandling.Ignore)]
        public long? DisplayPriceRepeated { get; set; }

        [JsonProperty("price_repeated", NullValueHandling = NullValueHandling.Ignore)]
        public string PriceRepeated { get; set; }

        [JsonProperty("marketable")]
        public bool Marketable { get; set; }

        [JsonProperty("droppable")]
        public bool Droppable { get; set; }

        [JsonProperty("selectable")]
        public bool Selectable { get; set; }

        [JsonProperty("additional_text", NullValueHandling = NullValueHandling.Ignore)]
        public string AdditionalText { get; set; }

        [JsonProperty("tags", NullValueHandling = NullValueHandling.Ignore)]
        public string Tags { get; set; }

        [JsonProperty("price_sliding", NullValueHandling = NullValueHandling.Ignore)]
        [JsonConverter(typeof(PriceSlidingConverter))]
        public PriceSliding? PriceSliding { get; set; }

        [JsonProperty("relation_options", NullValueHandling = NullValueHandling.Ignore)]
        [JsonConverter(typeof(RelationOptionsConverter))]
        public RelationOptions? RelationOptions { get; set; }

        [JsonProperty("relation_preselected_options", NullValueHandling = NullValueHandling.Ignore)]
        [JsonConverter(typeof(RelationPreselectedOptionsConverter))]
        public RelationPreselectedOptions? RelationPreselectedOptions { get; set; }

        [JsonProperty("option_type", NullValueHandling = NullValueHandling.Ignore)]
        public string OptionType { get; set; }
    }

    public partial class Version
    {
        [JsonProperty("date")]
        public DateTimeOffset Date { get; set; }

        [JsonProperty("log")]
        public string Log { get; set; }

        [JsonProperty("author")]
        public string Author { get; set; }

        [JsonProperty("file_name")]
        public string FileName { get; set; }

        [JsonProperty("stack")]
        public Stack Stack { get; set; }

        [JsonProperty("interface_version")]
        public string InterfaceVersion { get; set; }

        [JsonProperty("reference_data_build")]
        public string ReferenceDataBuild { get; set; }
    }

    public enum Stack { Cable };

    public enum AttributeSet { CheckoutOption, KdCableProducts };

    public enum Channel { Retail };

    public enum LifecycleStatus { Live };

    public enum PackageSubtypeId { Configurablecheckoutoptions, Fee, Goody, Hardware, Hidden, Option, Tariff };

    public enum PackageTypeId { CableIndependent, CableInternetPhone, CableTv };

    public enum PriceSliding { The1, The12, The1212, The2, The210, The24, The28, The3, The36, The39, The6 };

    public enum RelationOptions { RnrabwvfTovdlTotbyTovdsRnrwmRnrw1TotbnRnrabwToevsToevn };

    public enum RelationPreselectedOptions { Rnrn };

    public enum Status { Enabled };

    public enum VatEnum { TaxableGoods };

    public partial struct VatUnion
    {
        public VatEnum? Enum;
        public long? Integer;

        public static implicit operator VatUnion(VatEnum Enum) => new VatUnion { Enum = Enum };
        public static implicit operator VatUnion(long Integer) => new VatUnion { Integer = Integer };
    }

    internal static class Converter
    {
        public static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            MetadataPropertyHandling = MetadataPropertyHandling.Ignore,
            DateParseHandling = DateParseHandling.None,
            Converters =
            {
                StackConverter.Singleton,
                AttributeSetConverter.Singleton,
                ChannelConverter.Singleton,
                LifecycleStatusConverter.Singleton,
                PackageSubtypeIdConverter.Singleton,
                PackageTypeIdConverter.Singleton,
                PriceSlidingConverter.Singleton,
                RelationOptionsConverter.Singleton,
                RelationPreselectedOptionsConverter.Singleton,
                StatusConverter.Singleton,
                VatUnionConverter.Singleton,
                VatEnumConverter.Singleton,
                new IsoDateTimeConverter { DateTimeStyles = DateTimeStyles.AssumeUniversal }
            },
        };
    }

    internal class StackConverter : JsonConverter
    {
        public override bool CanConvert(Type t) => t == typeof(Stack) || t == typeof(Stack?);

        public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return null;
            }

            var value = serializer.Deserialize<string>(reader);
            if (value == "Cable")
            {
                return Stack.Cable;
            }
            throw new Exception("Cannot unmarshal type Stack");
        }

        public override void WriteJson(JsonWriter writer, object untypedValue, JsonSerializer serializer)
        {
            if (untypedValue == null)
            {
                serializer.Serialize(writer, null);
                return;
            }
            var value = (Stack)untypedValue;
            if (value == Stack.Cable)
            {
                serializer.Serialize(writer, "Cable");
                return;
            }
            throw new Exception("Cannot marshal type Stack");
        }

        public static readonly StackConverter Singleton = new StackConverter();
    }

    internal class AttributeSetConverter : JsonConverter
    {
        public override bool CanConvert(Type t) => t == typeof(AttributeSet) || t == typeof(AttributeSet?);

        public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return null;
            }

            var value = serializer.Deserialize<string>(reader);
            switch (value)
            {
                case "CheckoutOption":
                    return AttributeSet.CheckoutOption;
                case "KD_Cable_Products":
                    return AttributeSet.KdCableProducts;
            }
            throw new Exception("Cannot unmarshal type AttributeSet");
        }

        public override void WriteJson(JsonWriter writer, object untypedValue, JsonSerializer serializer)
        {
            if (untypedValue == null)
            {
                serializer.Serialize(writer, null);
                return;
            }
            var value = (AttributeSet)untypedValue;
            switch (value)
            {
                case AttributeSet.CheckoutOption:
                    serializer.Serialize(writer, "CheckoutOption");
                    return;
                case AttributeSet.KdCableProducts:
                    serializer.Serialize(writer, "KD_Cable_Products");
                    return;
            }
            throw new Exception("Cannot marshal type AttributeSet");
        }

        public static readonly AttributeSetConverter Singleton = new AttributeSetConverter();
    }

    internal class ChannelConverter : JsonConverter
    {
        public override bool CanConvert(Type t) => t == typeof(Channel) || t == typeof(Channel?);

        public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return null;
            }

            var value = serializer.Deserialize<string>(reader);
            if (value == "retail")
            {
                return Channel.Retail;
            }
            throw new Exception("Cannot unmarshal type Channel");
        }

        public override void WriteJson(JsonWriter writer, object untypedValue, JsonSerializer serializer)
        {
            if (untypedValue == null)
            {
                serializer.Serialize(writer, null);
                return;
            }
            var value = (Channel)untypedValue;
            if (value == Channel.Retail)
            {
                serializer.Serialize(writer, "retail");
                return;
            }
            throw new Exception("Cannot marshal type Channel");
        }

        public static readonly ChannelConverter Singleton = new ChannelConverter();
    }

    internal class LifecycleStatusConverter : JsonConverter
    {
        public override bool CanConvert(Type t) => t == typeof(LifecycleStatus) || t == typeof(LifecycleStatus?);

        public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return null;
            }

            var value = serializer.Deserialize<string>(reader);
            if (value == "live")
            {
                return LifecycleStatus.Live;
            }
            throw new Exception("Cannot unmarshal type LifecycleStatus");
        }

        public override void WriteJson(JsonWriter writer, object untypedValue, JsonSerializer serializer)
        {
            if (untypedValue == null)
            {
                serializer.Serialize(writer, null);
                return;
            }
            var value = (LifecycleStatus)untypedValue;
            if (value == LifecycleStatus.Live)
            {
                serializer.Serialize(writer, "live");
                return;
            }
            throw new Exception("Cannot marshal type LifecycleStatus");
        }

        public static readonly LifecycleStatusConverter Singleton = new LifecycleStatusConverter();
    }

    internal class PackageSubtypeIdConverter : JsonConverter
    {
        public override bool CanConvert(Type t) => t == typeof(PackageSubtypeId) || t == typeof(PackageSubtypeId?);

        public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return null;
            }

            var value = serializer.Deserialize<string>(reader);
            switch (value)
            {
                case "Fee":
                    return PackageSubtypeId.Fee;
                case "Goody":
                    return PackageSubtypeId.Goody;
                case "Hardware":
                    return PackageSubtypeId.Hardware;
                case "Option":
                    return PackageSubtypeId.Option;
                case "Tariff":
                    return PackageSubtypeId.Tariff;
                case "configurablecheckoutoptions":
                    return PackageSubtypeId.Configurablecheckoutoptions;
                case "hidden":
                    return PackageSubtypeId.Hidden;
            }
            throw new Exception("Cannot unmarshal type PackageSubtypeId");
        }

        public override void WriteJson(JsonWriter writer, object untypedValue, JsonSerializer serializer)
        {
            if (untypedValue == null)
            {
                serializer.Serialize(writer, null);
                return;
            }
            var value = (PackageSubtypeId)untypedValue;
            switch (value)
            {
                case PackageSubtypeId.Fee:
                    serializer.Serialize(writer, "Fee");
                    return;
                case PackageSubtypeId.Goody:
                    serializer.Serialize(writer, "Goody");
                    return;
                case PackageSubtypeId.Hardware:
                    serializer.Serialize(writer, "Hardware");
                    return;
                case PackageSubtypeId.Option:
                    serializer.Serialize(writer, "Option");
                    return;
                case PackageSubtypeId.Tariff:
                    serializer.Serialize(writer, "Tariff");
                    return;
                case PackageSubtypeId.Configurablecheckoutoptions:
                    serializer.Serialize(writer, "configurablecheckoutoptions");
                    return;
                case PackageSubtypeId.Hidden:
                    serializer.Serialize(writer, "hidden");
                    return;
            }
            throw new Exception("Cannot marshal type PackageSubtypeId");
        }

        public static readonly PackageSubtypeIdConverter Singleton = new PackageSubtypeIdConverter();
    }

    internal class PackageTypeIdConverter : JsonConverter
    {
        public override bool CanConvert(Type t) => t == typeof(PackageTypeId) || t == typeof(PackageTypeId?);

        public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return null;
            }

            var value = serializer.Deserialize<string>(reader);
            switch (value)
            {
                case "CABLE_INDEPENDENT":
                    return PackageTypeId.CableIndependent;
                case "CABLE_INTERNET_PHONE":
                    return PackageTypeId.CableInternetPhone;
                case "CABLE_TV":
                    return PackageTypeId.CableTv;
            }
            throw new Exception("Cannot unmarshal type PackageTypeId");
        }

        public override void WriteJson(JsonWriter writer, object untypedValue, JsonSerializer serializer)
        {
            if (untypedValue == null)
            {
                serializer.Serialize(writer, null);
                return;
            }
            var value = (PackageTypeId)untypedValue;
            switch (value)
            {
                case PackageTypeId.CableIndependent:
                    serializer.Serialize(writer, "CABLE_INDEPENDENT");
                    return;
                case PackageTypeId.CableInternetPhone:
                    serializer.Serialize(writer, "CABLE_INTERNET_PHONE");
                    return;
                case PackageTypeId.CableTv:
                    serializer.Serialize(writer, "CABLE_TV");
                    return;
            }
            throw new Exception("Cannot marshal type PackageTypeId");
        }

        public static readonly PackageTypeIdConverter Singleton = new PackageTypeIdConverter();
    }

    internal class PriceSlidingConverter : JsonConverter
    {
        public override bool CanConvert(Type t) => t == typeof(PriceSliding) || t == typeof(PriceSliding?);

        public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return null;
            }

            var value = serializer.Deserialize<string>(reader);
            switch (value)
            {
                case "12:":
                    return PriceSliding.The12;
                case "12:12:":
                    return PriceSliding.The1212;
                case "1:":
                    return PriceSliding.The1;
                case "24:":
                    return PriceSliding.The24;
                case "2:":
                    return PriceSliding.The2;
                case "2:10:":
                    return PriceSliding.The210;
                case "2:8:":
                    return PriceSliding.The28;
                case "3:":
                    return PriceSliding.The3;
                case "3:6:":
                    return PriceSliding.The36;
                case "3:9:":
                    return PriceSliding.The39;
                case "6:":
                    return PriceSliding.The6;
            }
            throw new Exception("Cannot unmarshal type PriceSliding");
        }

        public override void WriteJson(JsonWriter writer, object untypedValue, JsonSerializer serializer)
        {
            if (untypedValue == null)
            {
                serializer.Serialize(writer, null);
                return;
            }
            var value = (PriceSliding)untypedValue;
            switch (value)
            {
                case PriceSliding.The12:
                    serializer.Serialize(writer, "12:");
                    return;
                case PriceSliding.The1212:
                    serializer.Serialize(writer, "12:12:");
                    return;
                case PriceSliding.The1:
                    serializer.Serialize(writer, "1:");
                    return;
                case PriceSliding.The24:
                    serializer.Serialize(writer, "24:");
                    return;
                case PriceSliding.The2:
                    serializer.Serialize(writer, "2:");
                    return;
                case PriceSliding.The210:
                    serializer.Serialize(writer, "2:10:");
                    return;
                case PriceSliding.The28:
                    serializer.Serialize(writer, "2:8:");
                    return;
                case PriceSliding.The3:
                    serializer.Serialize(writer, "3:");
                    return;
                case PriceSliding.The36:
                    serializer.Serialize(writer, "3:6:");
                    return;
                case PriceSliding.The39:
                    serializer.Serialize(writer, "3:9:");
                    return;
                case PriceSliding.The6:
                    serializer.Serialize(writer, "6:");
                    return;
            }
            throw new Exception("Cannot marshal type PriceSliding");
        }

        public static readonly PriceSlidingConverter Singleton = new PriceSlidingConverter();
    }

    internal class RelationOptionsConverter : JsonConverter
    {
        public override bool CanConvert(Type t) => t == typeof(RelationOptions) || t == typeof(RelationOptions?);

        public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return null;
            }

            var value = serializer.Deserialize<string>(reader);
            if (value == "RNRABWVF,TOVDL,TOTBY,TOVDS,RNRWM,RNRW1,TOTBN,RNRABW,TOEVS,TOEVN")
            {
                return RelationOptions.RnrabwvfTovdlTotbyTovdsRnrwmRnrw1TotbnRnrabwToevsToevn;
            }
            throw new Exception("Cannot unmarshal type RelationOptions");
        }

        public override void WriteJson(JsonWriter writer, object untypedValue, JsonSerializer serializer)
        {
            if (untypedValue == null)
            {
                serializer.Serialize(writer, null);
                return;
            }
            var value = (RelationOptions)untypedValue;
            if (value == RelationOptions.RnrabwvfTovdlTotbyTovdsRnrwmRnrw1TotbnRnrabwToevsToevn)
            {
                serializer.Serialize(writer, "RNRABWVF,TOVDL,TOTBY,TOVDS,RNRWM,RNRW1,TOTBN,RNRABW,TOEVS,TOEVN");
                return;
            }
            throw new Exception("Cannot marshal type RelationOptions");
        }

        public static readonly RelationOptionsConverter Singleton = new RelationOptionsConverter();
    }

    internal class RelationPreselectedOptionsConverter : JsonConverter
    {
        public override bool CanConvert(Type t) => t == typeof(RelationPreselectedOptions) || t == typeof(RelationPreselectedOptions?);

        public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return null;
            }

            var value = serializer.Deserialize<string>(reader);
            if (value == "RNRN")
            {
                return RelationPreselectedOptions.Rnrn;
            }
            throw new Exception("Cannot unmarshal type RelationPreselectedOptions");
        }

        public override void WriteJson(JsonWriter writer, object untypedValue, JsonSerializer serializer)
        {
            if (untypedValue == null)
            {
                serializer.Serialize(writer, null);
                return;
            }
            var value = (RelationPreselectedOptions)untypedValue;
            if (value == RelationPreselectedOptions.Rnrn)
            {
                serializer.Serialize(writer, "RNRN");
                return;
            }
            throw new Exception("Cannot marshal type RelationPreselectedOptions");
        }

        public static readonly RelationPreselectedOptionsConverter Singleton = new RelationPreselectedOptionsConverter();
    }

    internal class StatusConverter : JsonConverter
    {
        public override bool CanConvert(Type t) => t == typeof(Status) || t == typeof(Status?);

        public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return null;
            }

            var value = serializer.Deserialize<string>(reader);
            if (value == "Enabled")
            {
                return Status.Enabled;
            }
            throw new Exception("Cannot unmarshal type Status");
        }

        public override void WriteJson(JsonWriter writer, object untypedValue, JsonSerializer serializer)
        {
            if (untypedValue == null)
            {
                serializer.Serialize(writer, null);
                return;
            }
            var value = (Status)untypedValue;
            if (value == Status.Enabled)
            {
                serializer.Serialize(writer, "Enabled");
                return;
            }
            throw new Exception("Cannot marshal type Status");
        }

        public static readonly StatusConverter Singleton = new StatusConverter();
    }

    internal class VatUnionConverter : JsonConverter
    {
        public override bool CanConvert(Type t) => t == typeof(VatUnion) || t == typeof(VatUnion?);

        public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
        {
            switch (reader.TokenType)
            {
                case JsonToken.Integer:
                    var integerValue = serializer.Deserialize<long>(reader);
                    return new VatUnion { Integer = integerValue };
                case JsonToken.String:
                case JsonToken.Date:
                    var stringValue = serializer.Deserialize<string>(reader);
                    if (stringValue == "Taxable Goods")
                    {
                        return new VatUnion { Enum = VatEnum.TaxableGoods };
                    }
                    break;
            }
            throw new Exception("Cannot unmarshal type VatUnion");
        }

        public override void WriteJson(JsonWriter writer, object untypedValue, JsonSerializer serializer)
        {
            var value = (VatUnion)untypedValue;
            if (value.Integer != null)
            {
                serializer.Serialize(writer, value.Integer.Value);
                return;
            }
            if (value.Enum != null)
            {
                if (value.Enum == VatEnum.TaxableGoods)
                {
                    serializer.Serialize(writer, "Taxable Goods");
                    return;
                }
            }
            throw new Exception("Cannot marshal type VatUnion");
        }

        public static readonly VatUnionConverter Singleton = new VatUnionConverter();
    }

    internal class VatEnumConverter : JsonConverter
    {
        public override bool CanConvert(Type t) => t == typeof(VatEnum) || t == typeof(VatEnum?);

        public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return null;
            }

            var value = serializer.Deserialize<string>(reader);
            if (value == "Taxable Goods")
            {
                return VatEnum.TaxableGoods;
            }
            throw new Exception("Cannot unmarshal type VatEnum");
        }

        public override void WriteJson(JsonWriter writer, object untypedValue, JsonSerializer serializer)
        {
            if (untypedValue == null)
            {
                serializer.Serialize(writer, null);
                return;
            }
            var value = (VatEnum)untypedValue;
            if (value == VatEnum.TaxableGoods)
            {
                serializer.Serialize(writer, "Taxable Goods");
                return;
            }
            throw new Exception("Cannot marshal type VatEnum");
        }

        public static readonly VatEnumConverter Singleton = new VatEnumConverter();
    }
}

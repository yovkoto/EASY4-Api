namespace Light.Easy.Osf.Domain.JsonExportModels.Fixed
{
    using System;
    using System.Collections.Generic;

    using System.Globalization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    public class FixedExportCatalogResponseModel
    {
        [JsonProperty("ExportCatalogResponse")]
        public FixedExportCatalogResponse ExportCatalogResponse { get; set; }
    }

    public class FixedExportCatalogResponse
    {
        [JsonProperty("versions")]
        public IEnumerable<Version> Versions { get; set; }

        [JsonProperty("categories")]
        public IEnumerable<Category> Categories { get; set; }

        [JsonProperty("products")]
        public IEnumerable<Product> Products { get; set; }
    }

    public class Category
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
        public string Stack { get; set; }

        [JsonProperty("product_list")]
        public IEnumerable<string> ProductList { get; set; }

        [JsonProperty("family_category_sorting", NullValueHandling = NullValueHandling.Ignore)]
        public long? FamilyCategorySorting { get; set; }
    }


    public class Product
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
        public long Vat { get; set; }

        [JsonProperty("status")]
        [JsonConverter(typeof(StatusConverter))]
        public Status Status { get; set; }

        [JsonProperty("product_visibility")]
        public string ProductVisibility { get; set; }

        [JsonProperty("effective_date", NullValueHandling = NullValueHandling.Ignore)]
        public DateTimeOffset? EffectiveDate { get; set; }

        [JsonProperty("expiration_date", NullValueHandling = NullValueHandling.Ignore)]
        public DateTimeOffset? ExpirationDate { get; set; }

        [JsonProperty("maf", NullValueHandling = NullValueHandling.Ignore)]
        public double? Maf { get; set; }

        [JsonProperty("price")]
        public double Price { get; set; }

        [JsonProperty("sorting", NullValueHandling = NullValueHandling.Ignore)]
        public long? Sorting { get; set; }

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

        [JsonProperty("hierarchy_value", NullValueHandling = NullValueHandling.Ignore)]
        public long? HierarchyValue { get; set; }

        [JsonProperty("contract_value", NullValueHandling = NullValueHandling.Ignore)]
        public long? ContractValue { get; set; }

        [JsonProperty("product_family_id", NullValueHandling = NullValueHandling.Ignore)]
        [JsonConverter(typeof(ProductFamilyIdConverter))]
        public ProductFamilyId? ProductFamilyId { get; set; }

        [JsonProperty("product_version_id", NullValueHandling = NullValueHandling.Ignore)]
        public long? ProductVersionId { get; set; }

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

        [JsonProperty("product_type", NullValueHandling = NullValueHandling.Ignore)]
        [JsonConverter(typeof(ProductTypeConverter))]
        public ProductType? ProductType { get; set; }

        [JsonProperty("prepaid")]
        public bool Prepaid { get; set; }

        [JsonProperty("marketable")]
        public bool Marketable { get; set; }

        [JsonProperty("droppable")]
        public bool Droppable { get; set; }

        [JsonProperty("selectable")]
        public bool Selectable { get; set; }

        [JsonProperty("minimum_contract_duration", NullValueHandling = NullValueHandling.Ignore)]
        public long? MinimumContractDuration { get; set; }

        [JsonProperty("minimum_contract_duration_unit", NullValueHandling = NullValueHandling.Ignore)]
        [JsonConverter(typeof(DiscountPeriodConverter))]
        public DiscountPeriod? MinimumContractDurationUnit { get; set; }

        [JsonProperty("additional_text", NullValueHandling = NullValueHandling.Ignore)]
        public string AdditionalText { get; set; }

        [JsonProperty("option_type", NullValueHandling = NullValueHandling.Ignore)]
        public string OptionType { get; set; }

        [JsonProperty("discount_period_amount", NullValueHandling = NullValueHandling.Ignore)]
        public long? DiscountPeriodAmount { get; set; }

        [JsonProperty("discount_period", NullValueHandling = NullValueHandling.Ignore)]
        [JsonConverter(typeof(DiscountPeriodConverter))]
        public DiscountPeriod? DiscountPeriod { get; set; }

        [JsonProperty("maf_discount", NullValueHandling = NullValueHandling.Ignore)]
        public double? MafDiscount { get; set; }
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
        public string Stack { get; set; }

        [JsonProperty("interface_version")]
        public string InterfaceVersion { get; set; }

        [JsonProperty("reference_data_build")]
        [JsonConverter(typeof(ParseStringConverter))]
        public long ReferenceDataBuild { get; set; }
    }

    public enum AttributeSet { CheckoutOption, FnAccessory, FnHardware, FnOptions, FnPromotion, FnSalesPackage };

    public enum Channel { Retail };

    public enum DiscountPeriod { Month };

    public enum LifecycleStatus { Future, Legacy, Live };

    public enum PackageSubtypeId { AccessTechnology, AdditionalServices, Configurablecheckoutoptions, Goody, Hardware, Option, Tariff };

    public enum PackageTypeId { Dsl, Fibre, Lte };

    public enum ProductFamilyId { FnFamily1, FnFamily10, FnFamily12, FnFamily13, FnFamily14, FnFamily15, FnFamily16, FnFamily18, FnFamily19, FnFamily2, FnFamily20, FnFamily21, FnFamily22, FnFamily23, FnFamily24, FnFamily27, FnFamily28, FnFamily3, FnFamily30, FnFamily36, FnFamily37, FnFamily38, FnFamily39, FnFamily4, FnFamily40, FnFamily5, FnFamily6, FnFamily7, FnFamily8, FnFamily9 };

    public enum Status { Enabled };

    public partial struct ProductType
    {
        public PackageTypeId? Enum;
        public PackageTypeId[] StringArray;

        public static implicit operator ProductType(PackageTypeId Enum) => new ProductType { Enum = Enum };
        public static implicit operator ProductType(PackageTypeId[] StringArray) => new ProductType { StringArray = StringArray };
    }

    internal static class Converter
    {
        public static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            MetadataPropertyHandling = MetadataPropertyHandling.Ignore,
            DateParseHandling = DateParseHandling.None,
            Converters =
            {
                AttributeSetConverter.Singleton,
                ChannelConverter.Singleton,
                DiscountPeriodConverter.Singleton,
                LifecycleStatusConverter.Singleton,
                PackageSubtypeIdConverter.Singleton,
                PackageTypeIdConverter.Singleton,
                ProductFamilyIdConverter.Singleton,
                ProductTypeConverter.Singleton,
                StatusConverter.Singleton,
                new IsoDateTimeConverter { DateTimeStyles = DateTimeStyles.AssumeUniversal }
            },
        };
    }

    internal class AttributeSetConverter : JsonConverter
    {
        public override bool CanConvert(Type t) => t == typeof(AttributeSet) || t == typeof(AttributeSet?);

        public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;
            var value = serializer.Deserialize<string>(reader);
            switch (value)
            {
                case "CheckoutOption":
                    return AttributeSet.CheckoutOption;
                case "FN_Accessory":
                    return AttributeSet.FnAccessory;
                case "FN_Hardware":
                    return AttributeSet.FnHardware;
                case "FN_Options":
                    return AttributeSet.FnOptions;
                case "FN_Promotion":
                    return AttributeSet.FnPromotion;
                case "FN_SalesPackage":
                    return AttributeSet.FnSalesPackage;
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
                case AttributeSet.FnAccessory:
                    serializer.Serialize(writer, "FN_Accessory");
                    return;
                case AttributeSet.FnHardware:
                    serializer.Serialize(writer, "FN_Hardware");
                    return;
                case AttributeSet.FnOptions:
                    serializer.Serialize(writer, "FN_Options");
                    return;
                case AttributeSet.FnPromotion:
                    serializer.Serialize(writer, "FN_Promotion");
                    return;
                case AttributeSet.FnSalesPackage:
                    serializer.Serialize(writer, "FN_SalesPackage");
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
            if (reader.TokenType == JsonToken.Null) return null;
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

    internal class DiscountPeriodConverter : JsonConverter
    {
        public override bool CanConvert(Type t) => t == typeof(DiscountPeriod) || t == typeof(DiscountPeriod?);

        public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;
            var value = serializer.Deserialize<string>(reader);
            if (value == "MONTH")
            {
                return DiscountPeriod.Month;
            }
            throw new Exception("Cannot unmarshal type DiscountPeriod");
        }

        public override void WriteJson(JsonWriter writer, object untypedValue, JsonSerializer serializer)
        {
            if (untypedValue == null)
            {
                serializer.Serialize(writer, null);
                return;
            }
            var value = (DiscountPeriod)untypedValue;
            if (value == DiscountPeriod.Month)
            {
                serializer.Serialize(writer, "MONTH");
                return;
            }
            throw new Exception("Cannot marshal type DiscountPeriod");
        }

        public static readonly DiscountPeriodConverter Singleton = new DiscountPeriodConverter();
    }

    internal class LifecycleStatusConverter : JsonConverter
    {
        public override bool CanConvert(Type t) => t == typeof(LifecycleStatus) || t == typeof(LifecycleStatus?);

        public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;
            var value = serializer.Deserialize<string>(reader);
            switch (value)
            {
                case "future":
                    return LifecycleStatus.Future;
                case "legacy":
                    return LifecycleStatus.Legacy;
                case "live":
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
            switch (value)
            {
                case LifecycleStatus.Future:
                    serializer.Serialize(writer, "future");
                    return;
                case LifecycleStatus.Legacy:
                    serializer.Serialize(writer, "legacy");
                    return;
                case LifecycleStatus.Live:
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
            if (reader.TokenType == JsonToken.Null) return null;
            var value = serializer.Deserialize<string>(reader);
            switch (value)
            {
                case "Additional_services":
                    return PackageSubtypeId.AdditionalServices;
                case "Goody":
                    return PackageSubtypeId.Goody;
                case "Hardware":
                    return PackageSubtypeId.Hardware;
                case "Option":
                    return PackageSubtypeId.Option;
                case "Tariff":
                    return PackageSubtypeId.Tariff;
                case "access_technology":
                    return PackageSubtypeId.AccessTechnology;
                case "configurablecheckoutoptions":
                    return PackageSubtypeId.Configurablecheckoutoptions;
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
                case PackageSubtypeId.AdditionalServices:
                    serializer.Serialize(writer, "Additional_services");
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
                case PackageSubtypeId.AccessTechnology:
                    serializer.Serialize(writer, "access_technology");
                    return;
                case PackageSubtypeId.Configurablecheckoutoptions:
                    serializer.Serialize(writer, "configurablecheckoutoptions");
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
            if (reader.TokenType == JsonToken.Null) return null;
            var value = serializer.Deserialize<string>(reader);
            switch (value)
            {
                case "DSL":
                    return PackageTypeId.Dsl;
                case "LTE":
                    return PackageTypeId.Lte;
                case "fibre":
                    return PackageTypeId.Fibre;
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
                case PackageTypeId.Dsl:
                    serializer.Serialize(writer, "DSL");
                    return;
                case PackageTypeId.Lte:
                    serializer.Serialize(writer, "LTE");
                    return;
                case PackageTypeId.Fibre:
                    serializer.Serialize(writer, "fibre");
                    return;
            }
            throw new Exception("Cannot marshal type PackageTypeId");
        }

        public static readonly PackageTypeIdConverter Singleton = new PackageTypeIdConverter();
    }

    internal class ProductFamilyIdConverter : JsonConverter
    {
        public override bool CanConvert(Type t) => t == typeof(ProductFamilyId) || t == typeof(ProductFamilyId?);

        public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;
            var value = serializer.Deserialize<string>(reader);
            switch (value)
            {
                case "FNFamily1":
                    return ProductFamilyId.FnFamily1;
                case "FNFamily10":
                    return ProductFamilyId.FnFamily10;
                case "FNFamily12":
                    return ProductFamilyId.FnFamily12;
                case "FNFamily13":
                    return ProductFamilyId.FnFamily13;
                case "FNFamily14":
                    return ProductFamilyId.FnFamily14;
                case "FNFamily15":
                    return ProductFamilyId.FnFamily15;
                case "FNFamily16":
                    return ProductFamilyId.FnFamily16;
                case "FNFamily18":
                    return ProductFamilyId.FnFamily18;
                case "FNFamily19":
                    return ProductFamilyId.FnFamily19;
                case "FNFamily2":
                    return ProductFamilyId.FnFamily2;
                case "FNFamily20":
                    return ProductFamilyId.FnFamily20;
                case "FNFamily21":
                    return ProductFamilyId.FnFamily21;
                case "FNFamily22":
                    return ProductFamilyId.FnFamily22;
                case "FNFamily23":
                    return ProductFamilyId.FnFamily23;
                case "FNFamily24":
                    return ProductFamilyId.FnFamily24;
                case "FNFamily27":
                    return ProductFamilyId.FnFamily27;
                case "FNFamily28":
                    return ProductFamilyId.FnFamily28;
                case "FNFamily3":
                    return ProductFamilyId.FnFamily3;
                case "FNFamily30":
                    return ProductFamilyId.FnFamily30;
                case "FNFamily36":
                    return ProductFamilyId.FnFamily36;
                case "FNFamily37":
                    return ProductFamilyId.FnFamily37;
                case "FNFamily38":
                    return ProductFamilyId.FnFamily38;
                case "FNFamily39":
                    return ProductFamilyId.FnFamily39;
                case "FNFamily4":
                    return ProductFamilyId.FnFamily4;
                case "FNFamily40":
                    return ProductFamilyId.FnFamily40;
                case "FNFamily5":
                    return ProductFamilyId.FnFamily5;
                case "FNFamily6":
                    return ProductFamilyId.FnFamily6;
                case "FNFamily7":
                    return ProductFamilyId.FnFamily7;
                case "FNFamily8":
                    return ProductFamilyId.FnFamily8;
                case "FNFamily9":
                    return ProductFamilyId.FnFamily9;
            }
            throw new Exception("Cannot unmarshal type ProductFamilyId");
        }

        public override void WriteJson(JsonWriter writer, object untypedValue, JsonSerializer serializer)
        {
            if (untypedValue == null)
            {
                serializer.Serialize(writer, null);
                return;
            }
            var value = (ProductFamilyId)untypedValue;
            switch (value)
            {
                case ProductFamilyId.FnFamily1:
                    serializer.Serialize(writer, "FNFamily1");
                    return;
                case ProductFamilyId.FnFamily10:
                    serializer.Serialize(writer, "FNFamily10");
                    return;
                case ProductFamilyId.FnFamily12:
                    serializer.Serialize(writer, "FNFamily12");
                    return;
                case ProductFamilyId.FnFamily13:
                    serializer.Serialize(writer, "FNFamily13");
                    return;
                case ProductFamilyId.FnFamily14:
                    serializer.Serialize(writer, "FNFamily14");
                    return;
                case ProductFamilyId.FnFamily15:
                    serializer.Serialize(writer, "FNFamily15");
                    return;
                case ProductFamilyId.FnFamily16:
                    serializer.Serialize(writer, "FNFamily16");
                    return;
                case ProductFamilyId.FnFamily18:
                    serializer.Serialize(writer, "FNFamily18");
                    return;
                case ProductFamilyId.FnFamily19:
                    serializer.Serialize(writer, "FNFamily19");
                    return;
                case ProductFamilyId.FnFamily2:
                    serializer.Serialize(writer, "FNFamily2");
                    return;
                case ProductFamilyId.FnFamily20:
                    serializer.Serialize(writer, "FNFamily20");
                    return;
                case ProductFamilyId.FnFamily21:
                    serializer.Serialize(writer, "FNFamily21");
                    return;
                case ProductFamilyId.FnFamily22:
                    serializer.Serialize(writer, "FNFamily22");
                    return;
                case ProductFamilyId.FnFamily23:
                    serializer.Serialize(writer, "FNFamily23");
                    return;
                case ProductFamilyId.FnFamily24:
                    serializer.Serialize(writer, "FNFamily24");
                    return;
                case ProductFamilyId.FnFamily27:
                    serializer.Serialize(writer, "FNFamily27");
                    return;
                case ProductFamilyId.FnFamily28:
                    serializer.Serialize(writer, "FNFamily28");
                    return;
                case ProductFamilyId.FnFamily3:
                    serializer.Serialize(writer, "FNFamily3");
                    return;
                case ProductFamilyId.FnFamily30:
                    serializer.Serialize(writer, "FNFamily30");
                    return;
                case ProductFamilyId.FnFamily36:
                    serializer.Serialize(writer, "FNFamily36");
                    return;
                case ProductFamilyId.FnFamily37:
                    serializer.Serialize(writer, "FNFamily37");
                    return;
                case ProductFamilyId.FnFamily38:
                    serializer.Serialize(writer, "FNFamily38");
                    return;
                case ProductFamilyId.FnFamily39:
                    serializer.Serialize(writer, "FNFamily39");
                    return;
                case ProductFamilyId.FnFamily4:
                    serializer.Serialize(writer, "FNFamily4");
                    return;
                case ProductFamilyId.FnFamily40:
                    serializer.Serialize(writer, "FNFamily40");
                    return;
                case ProductFamilyId.FnFamily5:
                    serializer.Serialize(writer, "FNFamily5");
                    return;
                case ProductFamilyId.FnFamily6:
                    serializer.Serialize(writer, "FNFamily6");
                    return;
                case ProductFamilyId.FnFamily7:
                    serializer.Serialize(writer, "FNFamily7");
                    return;
                case ProductFamilyId.FnFamily8:
                    serializer.Serialize(writer, "FNFamily8");
                    return;
                case ProductFamilyId.FnFamily9:
                    serializer.Serialize(writer, "FNFamily9");
                    return;
            }
            throw new Exception("Cannot marshal type ProductFamilyId");
        }

        public static readonly ProductFamilyIdConverter Singleton = new ProductFamilyIdConverter();
    }

    internal class ProductTypeConverter : JsonConverter
    {
        public override bool CanConvert(Type t) => t == typeof(ProductType) || t == typeof(ProductType?);

        public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
        {
            switch (reader.TokenType)
            {
                case JsonToken.String:
                case JsonToken.Date:
                    var stringValue = serializer.Deserialize<string>(reader);
                    switch (stringValue)
                    {
                        case "DSL":
                            return new ProductType { Enum = PackageTypeId.Dsl };
                        case "LTE":
                            return new ProductType { Enum = PackageTypeId.Lte };
                        case "fibre":
                            return new ProductType { Enum = PackageTypeId.Fibre };
                    }
                    break;
                case JsonToken.StartArray:
                    var arrayValue = serializer.Deserialize<PackageTypeId[]>(reader);
                    return new ProductType { StringArray = arrayValue };
            }
            throw new Exception("Cannot unmarshal type ProductType");
        }

        public override void WriteJson(JsonWriter writer, object untypedValue, JsonSerializer serializer)
        {
            var value = (ProductType)untypedValue;
            if (value.Enum != null)
            {
                switch (value.Enum)
                {
                    case PackageTypeId.Dsl:
                        serializer.Serialize(writer, "DSL");
                        return;
                    case PackageTypeId.Lte:
                        serializer.Serialize(writer, "LTE");
                        return;
                    case PackageTypeId.Fibre:
                        serializer.Serialize(writer, "fibre");
                        return;
                }
            }
            if (value.StringArray != null)
            {
                serializer.Serialize(writer, value.StringArray);
                return;
            }
            throw new Exception("Cannot marshal type ProductType");
        }

        public static readonly ProductTypeConverter Singleton = new ProductTypeConverter();
    }

    internal class StatusConverter : JsonConverter
    {
        public override bool CanConvert(Type t) => t == typeof(Status) || t == typeof(Status?);

        public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;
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

    internal class ParseStringConverter : JsonConverter
    {
        public override bool CanConvert(Type t) => t == typeof(long) || t == typeof(long?);

        public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;
            var value = serializer.Deserialize<string>(reader);
            long l;
            if (Int64.TryParse(value, out l))
            {
                return l;
            }
            throw new Exception("Cannot unmarshal type long");
        }

        public override void WriteJson(JsonWriter writer, object untypedValue, JsonSerializer serializer)
        {
            if (untypedValue == null)
            {
                serializer.Serialize(writer, null);
                return;
            }
            var value = (long)untypedValue;
            serializer.Serialize(writer, value.ToString());
            return;
        }

        public static readonly ParseStringConverter Singleton = new ParseStringConverter();
    }
}

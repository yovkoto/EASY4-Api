namespace Light.Easy.Osf.Domain.JsonExportModels.Mobile
{
    using System;
    using System.Collections.Generic;

    using System.Globalization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    public partial class MobileExportCatalogResponseModel
    {
        [JsonProperty("ExportCatalogResponse")]
        public MobileExportCatalogResponse ExportCatalogResponse { get; set; }
    }

    public partial class MobileExportCatalogResponse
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

        [JsonProperty("family_category_sorting", NullValueHandling = NullValueHandling.Ignore)]
        public long? FamilyCategorySorting { get; set; }

        [JsonProperty("hide_not_selected_products")]
        public bool HideNotSelectedProducts { get; set; }

        [JsonProperty("stack")]
        public Stack Stack { get; set; }

        [JsonProperty("product_list")]
        public string[] ProductList { get; set; }

        [JsonProperty("description", NullValueHandling = NullValueHandling.Ignore)]
        public string Description { get; set; }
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
        public long Vat { get; set; }

        [JsonProperty("status")]
        [JsonConverter(typeof(StatusConverter))]
        public Status Status { get; set; }

        [JsonProperty("product_visibility")]
        public string ProductVisibility { get; set; }

        [JsonProperty("service_description", NullValueHandling = NullValueHandling.Ignore)]
        public string ServiceDescription { get; set; }

        [JsonProperty("effective_date")]
        public DateTimeOffset EffectiveDate { get; set; }

        [JsonProperty("maf", NullValueHandling = NullValueHandling.Ignore)]
        public double? Maf { get; set; }

        [JsonProperty("price")]
        public double Price { get; set; }

        [JsonProperty("initial_period", NullValueHandling = NullValueHandling.Ignore)]
        public long? InitialPeriod { get; set; }

        [JsonProperty("sorting", NullValueHandling = NullValueHandling.Ignore)]
        public long? Sorting { get; set; }

        [JsonProperty("initial_selectable", NullValueHandling = NullValueHandling.Ignore)]
        public long? InitialSelectable { get; set; }

        [JsonProperty("redplus_role")]
        [JsonConverter(typeof(RedplusRoleConverter))]
        public RedplusRole RedplusRole { get; set; }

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

        [JsonProperty("additional_period", NullValueHandling = NullValueHandling.Ignore)]
        public long? AdditionalPeriod { get; set; }

        [JsonProperty("init_cnl_notice_unit", NullValueHandling = NullValueHandling.Ignore)]
        public long? InitCnlNoticeUnit { get; set; }

        [JsonProperty("init_cnl_notice_prd", NullValueHandling = NullValueHandling.Ignore)]
        [JsonConverter(typeof(InitCnlNoticePrdConverter))]
        public InitCnlNoticePrd? InitCnlNoticePrd { get; set; }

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

        [JsonProperty("marketable")]
        public bool Marketable { get; set; }

        [JsonProperty("droppable")]
        public bool Droppable { get; set; }

        [JsonProperty("selectable")]
        public bool Selectable { get; set; }

        [JsonProperty("expiration_date", NullValueHandling = NullValueHandling.Ignore)]
        public DateTimeOffset? ExpirationDate { get; set; }

        [JsonProperty("article_no", NullValueHandling = NullValueHandling.Ignore)]
        public long? ArticleNo { get; set; }

        [JsonProperty("estimated_delivery_date", NullValueHandling = NullValueHandling.Ignore)]
        public DateTimeOffset? EstimatedDeliveryDate { get; set; }

        [JsonProperty("maf_discount", NullValueHandling = NullValueHandling.Ignore)]
        public double? MafDiscount { get; set; }

        [JsonProperty("maf_discount_percent", NullValueHandling = NullValueHandling.Ignore)]
        [JsonConverter(typeof(ParseStringConverter))]
        public long? MafDiscountPercent { get; set; }

        [JsonProperty("extra_handle_indicator", NullValueHandling = NullValueHandling.Ignore)]
        [JsonConverter(typeof(ExtraHandleIndicatorConverter))]
        public ExtraHandleIndicator? ExtraHandleIndicator { get; set; }

        [JsonProperty("service_name", NullValueHandling = NullValueHandling.Ignore)]
        public string ServiceName { get; set; }

        [JsonProperty("service_xpath", NullValueHandling = NullValueHandling.Ignore)]
        public string ServiceXpath { get; set; }

        [JsonProperty("price_discount_percent", NullValueHandling = NullValueHandling.Ignore)]
        [JsonConverter(typeof(ParseStringConverter))]
        public long? PriceDiscountPercent { get; set; }

        [JsonProperty("price_discount", NullValueHandling = NullValueHandling.Ignore)]
        public double? PriceDiscount { get; set; }
    }

    public partial class Version
    {
        [JsonProperty("date")]
        public DateTimeOffset Date { get; set; }

        [JsonProperty("log")]
        public Uri Log { get; set; }

        [JsonProperty("author")]
        public string Author { get; set; }

        [JsonProperty("file_name")]
        public string FileName { get; set; }

        [JsonProperty("stack")]
        [JsonConverter(typeof(StackConverter))]
        public Stack Stack { get; set; }

        [JsonProperty("interface_version")]
        public string InterfaceVersion { get; set; }

        [JsonProperty("reference_data_build")]
        [JsonConverter(typeof(ParseStringConverter))]
        public long ReferenceDataBuild { get; set; }
    }

    public enum Stack { Mobile, Prepaid };

    public enum AttributeSet { MobileAdditionalService, MobileDataTariff, MobileDevice, MobileFootnote, MobilePrepaidTariff, MobileVoiceDataTariff };

    public enum Channel { Retail };

    public enum ExtraHandleIndicator { Evn, His, Pbl };

    public enum InitCnlNoticePrd { D, M, W };

    public enum LifecycleStatus { Future, Legacy, Live };

    public enum PackageSubtypeId { Configurablecheckoutoptions, Device, Discount, Fee, Footnote, Option, Tariff };

    public enum ProductFamilyId { Data, Footnote, Gigacube, Hardware, VoiceData, Zuhause };

    public enum RedplusRole { Member, None, Owner };

    public enum Status { Disabled, Enabled };

    public partial struct PackageTypeId
    {
        public Stack? Enum;
        public Stack[] StringArray;

        public static implicit operator PackageTypeId(Stack Enum) => new PackageTypeId { Enum = Enum };
        public static implicit operator PackageTypeId(Stack[] StringArray) => new PackageTypeId { StringArray = StringArray };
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
                ExtraHandleIndicatorConverter.Singleton,
                InitCnlNoticePrdConverter.Singleton,
                LifecycleStatusConverter.Singleton,
                PackageSubtypeIdConverter.Singleton,
                PackageTypeIdConverter.Singleton,
                ProductFamilyIdConverter.Singleton,
                RedplusRoleConverter.Singleton,
                StatusConverter.Singleton,
                new IsoDateTimeConverter { DateTimeStyles = DateTimeStyles.AssumeUniversal }
            },
        };
    }

    internal class StackConverter : JsonConverter
    {
        public override bool CanConvert(Type t) => t == typeof(Stack) || t == typeof(Stack?);

        public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;
            var value = serializer.Deserialize<string>(reader);
            switch (value)
            {
                case "Mobile":
                    return Stack.Mobile;
                case "Prepaid":
                    return Stack.Prepaid;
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
            switch (value)
            {
                case Stack.Mobile:
                    serializer.Serialize(writer, "Mobile");
                    return;
                case Stack.Prepaid:
                    serializer.Serialize(writer, "Prepaid");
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
            if (reader.TokenType == JsonToken.Null) return null;
            var value = serializer.Deserialize<string>(reader);
            switch (value)
            {
                case "Mobile_Additional_Service":
                    return AttributeSet.MobileAdditionalService;
                case "Mobile_Data_Tariff":
                    return AttributeSet.MobileDataTariff;
                case "Mobile_Device":
                    return AttributeSet.MobileDevice;
                case "Mobile_Footnote":
                    return AttributeSet.MobileFootnote;
                case "Mobile_Prepaid_Tariff":
                    return AttributeSet.MobilePrepaidTariff;
                case "Mobile_Voice_Data_Tariff":
                    return AttributeSet.MobileVoiceDataTariff;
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
                case AttributeSet.MobileAdditionalService:
                    serializer.Serialize(writer, "Mobile_Additional_Service");
                    return;
                case AttributeSet.MobileDataTariff:
                    serializer.Serialize(writer, "Mobile_Data_Tariff");
                    return;
                case AttributeSet.MobileDevice:
                    serializer.Serialize(writer, "Mobile_Device");
                    return;
                case AttributeSet.MobileFootnote:
                    serializer.Serialize(writer, "Mobile_Footnote");
                    return;
                case AttributeSet.MobilePrepaidTariff:
                    serializer.Serialize(writer, "Mobile_Prepaid_Tariff");
                    return;
                case AttributeSet.MobileVoiceDataTariff:
                    serializer.Serialize(writer, "Mobile_Voice_Data_Tariff");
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

    internal class ExtraHandleIndicatorConverter : JsonConverter
    {
        public override bool CanConvert(Type t) => t == typeof(ExtraHandleIndicator) || t == typeof(ExtraHandleIndicator?);

        public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;
            var value = serializer.Deserialize<string>(reader);
            switch (value)
            {
                case "EVN":
                    return ExtraHandleIndicator.Evn;
                case "HIS":
                    return ExtraHandleIndicator.His;
                case "pbl":
                    return ExtraHandleIndicator.Pbl;
            }
            throw new Exception("Cannot unmarshal type ExtraHandleIndicator");
        }

        public override void WriteJson(JsonWriter writer, object untypedValue, JsonSerializer serializer)
        {
            if (untypedValue == null)
            {
                serializer.Serialize(writer, null);
                return;
            }
            var value = (ExtraHandleIndicator)untypedValue;
            switch (value)
            {
                case ExtraHandleIndicator.Evn:
                    serializer.Serialize(writer, "EVN");
                    return;
                case ExtraHandleIndicator.His:
                    serializer.Serialize(writer, "HIS");
                    return;
                case ExtraHandleIndicator.Pbl:
                    serializer.Serialize(writer, "pbl");
                    return;
            }
            throw new Exception("Cannot marshal type ExtraHandleIndicator");
        }

        public static readonly ExtraHandleIndicatorConverter Singleton = new ExtraHandleIndicatorConverter();
    }

    internal class InitCnlNoticePrdConverter : JsonConverter
    {
        public override bool CanConvert(Type t) => t == typeof(InitCnlNoticePrd) || t == typeof(InitCnlNoticePrd?);

        public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;
            var value = serializer.Deserialize<string>(reader);
            switch (value)
            {
                case "D":
                    return InitCnlNoticePrd.D;
                case "M":
                    return InitCnlNoticePrd.M;
                case "W":
                    return InitCnlNoticePrd.W;
            }
            throw new Exception("Cannot unmarshal type InitCnlNoticePrd");
        }

        public override void WriteJson(JsonWriter writer, object untypedValue, JsonSerializer serializer)
        {
            if (untypedValue == null)
            {
                serializer.Serialize(writer, null);
                return;
            }
            var value = (InitCnlNoticePrd)untypedValue;
            switch (value)
            {
                case InitCnlNoticePrd.D:
                    serializer.Serialize(writer, "D");
                    return;
                case InitCnlNoticePrd.M:
                    serializer.Serialize(writer, "M");
                    return;
                case InitCnlNoticePrd.W:
                    serializer.Serialize(writer, "W");
                    return;
            }
            throw new Exception("Cannot marshal type InitCnlNoticePrd");
        }

        public static readonly InitCnlNoticePrdConverter Singleton = new InitCnlNoticePrdConverter();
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

    internal class PackageSubtypeIdConverter : JsonConverter
    {
        public override bool CanConvert(Type t) => t == typeof(PackageSubtypeId) || t == typeof(PackageSubtypeId?);

        public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;
            var value = serializer.Deserialize<string>(reader);
            switch (value)
            {
                case "Device":
                    return PackageSubtypeId.Device;
                case "Discount":
                    return PackageSubtypeId.Discount;
                case "Fee":
                    return PackageSubtypeId.Fee;
                case "Footnote":
                    return PackageSubtypeId.Footnote;
                case "Option":
                    return PackageSubtypeId.Option;
                case "Tariff":
                    return PackageSubtypeId.Tariff;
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
                case PackageSubtypeId.Device:
                    serializer.Serialize(writer, "Device");
                    return;
                case PackageSubtypeId.Discount:
                    serializer.Serialize(writer, "Discount");
                    return;
                case PackageSubtypeId.Fee:
                    serializer.Serialize(writer, "Fee");
                    return;
                case PackageSubtypeId.Footnote:
                    serializer.Serialize(writer, "Footnote");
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
            switch (reader.TokenType)
            {
                case JsonToken.String:
                case JsonToken.Date:
                    var stringValue = serializer.Deserialize<string>(reader);
                    switch (stringValue)
                    {
                        case "Mobile":
                            return new PackageTypeId { Enum = Stack.Mobile };
                        case "Prepaid":
                            return new PackageTypeId { Enum = Stack.Prepaid };
                    }
                    break;
                case JsonToken.StartArray:
                    var arrayValue = serializer.Deserialize<Stack[]>(reader);
                    return new PackageTypeId { StringArray = arrayValue };
            }
            throw new Exception("Cannot unmarshal type PackageTypeId");
        }

        public override void WriteJson(JsonWriter writer, object untypedValue, JsonSerializer serializer)
        {
            var value = (PackageTypeId)untypedValue;
            if (value.Enum != null)
            {
                switch (value.Enum)
                {
                    case Stack.Mobile:
                        serializer.Serialize(writer, "Mobile");
                        return;
                    case Stack.Prepaid:
                        serializer.Serialize(writer, "Prepaid");
                        return;
                }
            }
            if (value.StringArray != null)
            {
                serializer.Serialize(writer, value.StringArray);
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
                case "DATA":
                    return ProductFamilyId.Data;
                case "FOOTNOTE":
                    return ProductFamilyId.Footnote;
                case "GIGACUBE":
                    return ProductFamilyId.Gigacube;
                case "HARDWARE":
                    return ProductFamilyId.Hardware;
                case "VOICE-DATA":
                    return ProductFamilyId.VoiceData;
                case "ZUHAUSE":
                    return ProductFamilyId.Zuhause;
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
                case ProductFamilyId.Data:
                    serializer.Serialize(writer, "DATA");
                    return;
                case ProductFamilyId.Footnote:
                    serializer.Serialize(writer, "FOOTNOTE");
                    return;
                case ProductFamilyId.Gigacube:
                    serializer.Serialize(writer, "GIGACUBE");
                    return;
                case ProductFamilyId.Hardware:
                    serializer.Serialize(writer, "HARDWARE");
                    return;
                case ProductFamilyId.VoiceData:
                    serializer.Serialize(writer, "VOICE-DATA");
                    return;
                case ProductFamilyId.Zuhause:
                    serializer.Serialize(writer, "ZUHAUSE");
                    return;
            }
            throw new Exception("Cannot marshal type ProductFamilyId");
        }

        public static readonly ProductFamilyIdConverter Singleton = new ProductFamilyIdConverter();
    }

    internal class RedplusRoleConverter : JsonConverter
    {
        public override bool CanConvert(Type t) => t == typeof(RedplusRole) || t == typeof(RedplusRole?);

        public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;
            var value = serializer.Deserialize<string>(reader);
            switch (value)
            {
                case "member":
                    return RedplusRole.Member;
                case "none":
                    return RedplusRole.None;
                case "owner":
                    return RedplusRole.Owner;
            }
            throw new Exception("Cannot unmarshal type RedplusRole");
        }

        public override void WriteJson(JsonWriter writer, object untypedValue, JsonSerializer serializer)
        {
            if (untypedValue == null)
            {
                serializer.Serialize(writer, null);
                return;
            }
            var value = (RedplusRole)untypedValue;
            switch (value)
            {
                case RedplusRole.Member:
                    serializer.Serialize(writer, "member");
                    return;
                case RedplusRole.None:
                    serializer.Serialize(writer, "none");
                    return;
                case RedplusRole.Owner:
                    serializer.Serialize(writer, "owner");
                    return;
            }
            throw new Exception("Cannot marshal type RedplusRole");
        }

        public static readonly RedplusRoleConverter Singleton = new RedplusRoleConverter();
    }

    internal class StatusConverter : JsonConverter
    {
        public override bool CanConvert(Type t) => t == typeof(Status) || t == typeof(Status?);

        public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;
            var value = serializer.Deserialize<string>(reader);
            switch (value)
            {
                case "Disabled":
                    return Status.Disabled;
                case "Enabled":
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
            switch (value)
            {
                case Status.Disabled:
                    serializer.Serialize(writer, "Disabled");
                    return;
                case Status.Enabled:
                    serializer.Serialize(writer, "Enabled");
                    return;
            }
            throw new Exception("Cannot marshal type Status");
        }

        public static readonly StatusConverter Singleton = new StatusConverter();
    }
}

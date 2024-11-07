namespace Light.Easy.Osf.Domain.PCat
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Osf.Domain.Common;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public partial class AllExportCatalogResponseModel
    {
        [JsonProperty("ExportCatalogResponse")]
        public Root ExportCatalogResponse { get; set; }
    }

    public class Root
    {
        [JsonProperty("versions")]
        public IEnumerable<Version> Versions { get; set; }

        [JsonProperty("categories")]
        public IEnumerable<Category> Categories { get; set; }

        [JsonProperty("products")]
        public IEnumerable<Product> Products { get; set; }

        [JsonProperty("compatibilities")]
        public IEnumerable<Compatibility> Compatibilities { get; set; }

        [JsonProperty("promotions")]
        public IEnumerable<Promotion> Promotions { get; set; }

        [JsonProperty("mixmatches")]
        public IEnumerable<Mixmatch> Mixmatches { get; set; }
    }

    public class Version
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
        public string ReferenceDataBuild { get; set; }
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
        public string[] ProductList { get; set; }

        [JsonProperty("family_category_sorting", NullValueHandling = NullValueHandling.Ignore)]
        public int? FamilyCategorySorting { get; set; }
    }

    public class Product
    {
        [JsonProperty("attribute_set")]
        public string AttributeSet { get; set; }

        [JsonProperty("sku")]
        public string Sku { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("package_type_id")]
        [JsonConverter(typeof(SingleOrArrayConverter<string>))]
        public string[] PackageTypeId { get; set; }

        [JsonProperty("package_subtype_id")]
        public string PackageSubtypeId { get; set; }

        [JsonProperty("vat")]
        public string Vat { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("product_visibility")]
        [JsonConverter(typeof(SingleOrArrayConverter<string>))]
        public string[] ProductVisibility { get; set; }

        [JsonProperty("stack")]
        public string Stack { get; set; }

        [JsonProperty("contract_summary_visibility")]
        public bool ContractSummaryVisibility { get; set; }

        [JsonProperty("effective_date")]
        public DateTimeOffset EffectiveDate { get; set; }

        [JsonProperty("expiration_date")]
        public DateTimeOffset ExpirationDate { get; set; }

        [JsonProperty("maf")]
        public decimal Maf { get; set; }

        [JsonProperty("maf_discount")]
        public decimal MafDiscount { get; set; }

        [JsonProperty("maf_discount_percent")]
        public string MafDiscountPercent { get; set; }

        [JsonProperty("sliding_calculator")]
        public string SlidingCalculator { get; set; }

        [JsonProperty("price")]
        public decimal Price { get; set; }

        [JsonProperty("price_discount")]
        public decimal PriceDiscount { get; set; }

        [JsonProperty("discount_period_amount")]
        public int DiscountPeriodAmount { get; set; }

        [JsonProperty("initial_period")]
        public int InitialPeriod { get; set; }

        [JsonProperty("sorting")]
        public long Sorting { get; set; }

        [JsonProperty("initial_selectable")]
        public long InitialSelectable { get; set; }

        [JsonProperty("ident_needed")]
        public bool IdentNeeded { get; set; }

        [JsonProperty("display_name_inventory")]
        public string DisplayNameInventory { get; set; }

        [JsonProperty("display_name_configurator")]
        public string DisplayNameConfigurator { get; set; }

        [JsonProperty("display_name_cart")]
        public string DisplayNameCart { get; set; }

        [JsonProperty("display_name_communication")]
        public string DisplayNameCommunication { get; set; }

        [JsonProperty("service_description")]
        public string ServiceDescription { get; set; }

        [JsonProperty("hierarchy_value")]
        public long HierarchyValue { get; set; }

        [JsonProperty("contract_value")]
        public long ContractValue { get; set; }

        [JsonProperty("product_family_id")]
        public string ProductFamilyId { get; set; }

        [JsonProperty("product_version_id")]
        public long ProductVersionId { get; set; }

        [JsonProperty("lifecycle_status")]
        public string LifecycleStatus { get; set; }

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

        [JsonProperty("additional_period")]
        public int AdditionalPeriod { get; set; }

        /// <summary>
        /// only Vf mobile: init_cnl_notice_prd
        /// </summary>
        [JsonProperty("init_cnl_notice_unit")]
        public int CancellationPeriodMobile { get; set; }

        /// <summary>
        /// for Vf: init_cnl_notice_unit
        /// </summary>
        [JsonProperty("init_cnl_notice_prd")]
        public string CancellationPeriodMobileUnit { get; set; }

        [JsonProperty("channel")]
        public string Channel { get; set; }

        [JsonProperty("article_no")]
        public long ArticleNo { get; set; }

        [JsonProperty("available_stock_ind")]
        public bool AvailableStockInd { get; set; }

        [JsonProperty("hwi_indicator")]
        public bool HwiIndicator { get; set; }

        [JsonProperty("checkout_product")]
        public bool CheckoutProduct { get; set; }

        [JsonProperty("pre_ordering")]
        public bool PreOrdering { get; set; }

        [JsonProperty("product_type")]
        public string ProductType { get; set; }

        [JsonProperty("prepaid")]
        public bool Prepaid { get; set; }

        [JsonProperty("minimum_contract_duration")]
        public int MinimumContractDuration { get; set; }

        [JsonProperty("minimum_contract_duration_unit")]
        public string MinimumContractDurationUnit { get; set; }

        /// <summary>
        /// for DSL only
        /// </summary>
        [JsonProperty("cancellation_period")]
        public int CancellationPeriod { get; set; }

        [JsonProperty("display_price_repeated")]
        public long DisplayPriceRepeated { get; set; }

        [JsonProperty("marketable")]
        public bool Marketable { get; set; }

        [JsonProperty("droppable")]
        public bool Droppable { get; set; }

        [JsonProperty("selectable")]
        public bool Selectable { get; set; }

        [JsonProperty("summary_text")]
        public string SummaryText { get; set; }

        [JsonProperty("characteristics")]
        public string Characteristics { get; set; }

        [JsonProperty("bandwidth_downstream_min")]
        public decimal BandwidthDownMin { get; set; }

        [JsonProperty("bandwidth_downstream_max")]
        public decimal BandwidthDownMax { get; set; }

        [JsonProperty("bandwidth_downstream_avg")]
        public decimal BandwidthDownAvg { get; set; }

        [JsonProperty("bandwidth_upstream_min")]
        public decimal BandwidthUpMin { get; set; }

        [JsonProperty("bandwidth_upstream_max")]
        public decimal BandwidthUpMax { get; set; }

        [JsonProperty("bandwidth_upstream_avg")]
        public decimal BandwidthUpAvg { get; set; }

        [JsonProperty("bandwidth_unit")]
        public string BandwidthUnit { get; set; }

        [JsonProperty("bandwidth_throttle_upstream_max")]
        public decimal ThrottleUpMax { get; set; }

        [JsonProperty("bandwidth_throttle_downstream_max")]
        public decimal ThrottleDownMax { get; set; }

        [JsonProperty("bandwidth_throttle_unit")]
        public string ThrottleUnit { get; set; }

        [JsonProperty("notice_prd_first_term")]
        public string CancellationPeriodCable { get; set; }

        [JsonProperty("notice_prd_first_term_unit")]
        public string CancellationPeriodCableUnit { get; set; }

        [JsonProperty("notice_prd_subsq_term")]
        public string ProlongationPeriodCable { get; set; }

        [JsonProperty("notice_prd_subsq_term_unit")]
        public string ProlongationPeriodCableUnit { get; set; }

        /// <summary>
        /// for cable
        /// </summary>
        [JsonProperty("price_sliding")]
        public string PriceSliding { get; set; }

        /// <summary>
        /// for cable
        /// </summary>
        [JsonProperty("price_repeated")]
        public string PriceRepeated { get; set; }

        [JsonIgnore]
        public bool IsOptionDiscountSliding
        {
            get
            {
                // mobile dsl
                if (this.MafDiscount > 0 && this.SlidingCalculator.IsNumeric())
                {
                    return true;
                }

                // cable
                if (this.PriceSliding != null)
                {
                    return true;
                }

                return false;
            }
        }

        [JsonIgnore]
        public int SlidingCalculatorNumber
        {
            get
            {
                return int.Parse(this.SlidingCalculator);
            }
        }

        public string GetFeatures(EOsfContainerType container)
        {
            if (container == EOsfContainerType.Cable)
            {
                return this.Characteristics;
            }
            else
            {
                return this.SummaryText ?? string.Empty;
            }
        }
    }

    internal class SingleOrArrayConverter<T> : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(T[]);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            var token = JToken.Load(reader);
            if (token.Type == JTokenType.Array)
            {
                return token.ToObject<T[]>();
            }

            return new T[] { token.ToObject<T>() };
        }

        public override bool CanWrite
        {
            get { return false; }
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }
    }

    public class Compatibility
    {
        [JsonProperty("stack")]
        public string Stack { get; set; }

        [JsonProperty("rule_title")]
        public string RuleTitle { get; set; }

        [JsonProperty("rule_description")]
        public string RuleDescription { get; set; }

        [JsonProperty("rule_origin")]
        public string RuleOrigin { get; set; }

        [JsonProperty("source")]
        public string Source { get; set; }

        [JsonProperty("target")]
        public string Target { get; set; }

        [JsonProperty("priority")]
        public string Priority { get; set; }

        [JsonProperty("package_type_id")]
        public string PackageTypeId { get; set; }

        [JsonProperty("operation_type")]
        public string OperationType { get; set; }

        [JsonProperty("operation")]
        public string Operation { get; set; }

        [JsonProperty("channel")]
        public string Channel { get; set; }

        [JsonProperty("process_context")]
        public string ProcessContext { get; set; }

        [JsonProperty("override_initial_selectable")]
        public bool OverrideInitialSelectable { get; set; }

        [JsonProperty("source_collection")]
        public string SourceCollection { get; set; }

        [JsonProperty("source_is_contract")]
        public bool SourceIsContract { get; set; }

        [JsonProperty("effective_date")]
        public DateTimeOffset EffectiveDate { get; set; }
    }

    public class Promotion
    {
        [JsonProperty("stack")]
        public string Stack { get; set; }

        [JsonProperty("rule_title")]
        public string RuleTitle { get; set; }

        [JsonProperty("rule_description")]
        public string RuleDescription { get; set; }

        [JsonProperty("priority")]
        public string Priority { get; set; }

        [JsonProperty("is_promo")]
        public bool IsPromo { get; set; }

        [JsonProperty("is_active")]
        public bool IsActive { get; set; }

        [JsonProperty("action")]
        public string Action { get; set; }

        [JsonProperty("action_scope_category")]
        public string ActionScopeCategory { get; set; }

        [JsonProperty("channel")]
        public string Channel { get; set; }

        [JsonProperty("based_on_product")]
        public string BasedOnProduct { get; set; }

        [JsonProperty("based_on_process_context")]
        public string BasedOnProcessContext { get; set; }

        [JsonProperty("effective_date")]
        public DateTimeOffset EffectiveDate { get; set; }

        [JsonProperty("show_hint_once")]
        public bool ShowHintOnce { get; set; }

        [JsonProperty("package_type_id")]
        public string PackageTypeId { get; set; }
    }

    public class Mixmatch
    {
        [JsonProperty("source_sku")]
        public string SourceSku { get; set; }

        [JsonProperty("target_sku")]
        public string TargetSku { get; set; }

        [JsonProperty("maf")]
        public long Maf { get; set; }

        [JsonProperty("channel")]
        public string Channel { get; set; }

        [JsonProperty("priority")]
        public string Priority { get; set; }

        [JsonProperty("pricelist")]
        public long Pricelist { get; set; }

        [JsonProperty("effective_date")]
        public DateTimeOffset EffectiveDate { get; set; }

        [JsonProperty("expiration_date")]
        public DateTimeOffset ExpirationDate { get; set; }
    }
}
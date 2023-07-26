namespace Light.Easy.Osf.Domain.PcatEx
{
    using System;
    using System.Collections.Generic;

    public class PcatExCatalogResponseModel
    {
        public class PcatExResponseModel
        {
            public ExportCatalogResponse ExportCatalogResponse { get; set; }
        }

        public class ExportCatalogResponse
        {
            public IEnumerable<Version> versions { get; set; }

            public IEnumerable<Category> categories { get; set; }

            public IEnumerable<Product> products { get; set; }

            public IEnumerable<Compatibility> compatibilies { get; set; }

            public IEnumerable<Mixmatch> mixmatches { get; set; }

            public IEnumerable<Promotion> promotions { get; set; }
        }

        public class Version
        {
            public string date { get; set; }

            public string log { get; set; }

            public string author { get; set; }

            public string file_name { get; set; }

            public string stack { get; set; }

            public string interface_version { get; set; }

            public string reference_data_build { get; set; }
        }

        public class Category
        {
            public string name { get; set; }

            public bool is_family { get; set; }

            public bool is_anchor { get; set; }

            public bool mutually_exclusive { get; set; }

            public string category_tree { get; set; }

            public string parent_category_name { get; set; }

            public string description { get; set; }

            public int family_category_sorting { get; set; }

            public bool hide_not_selected_products { get; set; }

            public string stack { get; set; }

            public List<string> product_list { get; set; }
        }

        public class Product
        {
            public string attribue_set { get; set; }

            public string sku { get; set; }

            public string name { get; set; }

            public string package_type_id { get; set; }

            public string package_subtype_id { get; set; }

            public int vat { get; set; }

            public string status { get; set; }

            public string product_visibility { get; set; }

            public string stack { get; set; }

            public string service_description { get; set; }

            public DateTime effective_date { get; set; }

            public DateTime expiration_date { get; set; }

            public int maf { get; set; }

            public int price { get; set; }

            public int initial_period { get; set; }

            public int sorting { get; set; }

            public int initial_selectable { get; set; }

            public string redplus_role { get; set; }

            public bool ident_needed { get; set; }

            public string display_name_inventory { get; set; }

            public string display_name_configurator { get; set; }

            public string display_name_cart { get; set; }

            public string display_name_communication { get; set; }

            public int hierarchy_value { get; set; }

            public int contract_value { get; set; }

            public string product_family_id { get; set; }

            public int product_version_id { get; set; }

            public string lifecycle_status { get; set; }

            public bool dtc_restrict_ind { get; set; }

            public bool ask_confirmation_first { get; set; }

            public bool preselect { get; set; }

            public bool use_service_value { get; set; }

            public string service_name { get; set; }

            public string service_xpath { get; set; }

            public bool sim_only { get; set; }

            public DateTime product_launch_date { get; set; }

            public int additional_period { get; set; }

            public int init_cnl_notice_unit { get; set; }

            public string init_cnl_notice_prd { get; set; }

            public string extra_handle_indicator { get; set; }

            public int maf_discount { get; set; }

            public string maf_discount_percent { get; set; }

            public int discount_period_amount { get; set; }

            public string discount_period { get; set; }

            public int price_discount { get; set; }

            public string price_discount_percent { get; set; }

            public string option_type { get; set; }

            public int option_ranking { get; set; }

            public string channel { get; set; }

            public int article_no { get; set; }

            public bool available_stock_ind { get; set; }

            public string hwi_indicator { get; set; }

            public bool checkout_product { get; set; }

            public bool pre_ordering { get; set; }

            public DateTime estimated_delivery_date { get; set; }

            public string product_type { get; set; }

            public string additional_text { get; set; }

            public string confirmation_text { get; set; }

            public bool prepaid { get; set; }

            public int minimum_contract_duration { get; set; }

            public string minimum_contract_duration_unit { get; set; }

            public string type { get; set; }

            public string service_category { get; set; }

            public string tags { get; set; }

            public int display_price_repeated { get; set; }

            public string display_price_sliding { get; set; }

            public string price_billing_frequency { get; set; }

            public string price_sliding { get; set; }

            public string price_repeated { get; set; }

            public string relation_alternatives { get; set; }

            public string relation_excludes { get; set; }

            public string relation_upgrades { get; set; }

            public string relation_options { get; set; }

            public string relation_preselected_options { get; set; }

            public string relation_mandatory_options { get; set; }

            public string relation_components { get; set; }

            public string relation_devices { get; set; }

            public string relation_fees { get; set; }

            public bool marketable { get; set; }

            public bool droppable { get; set; }

            public bool selectable { get; set; }

            public List<Product> products { get; set; }
        }

        public class Compatibility
        {
            public string stack { get; set; }

            public string rule_title { get; set; }

            public string source { get; set; }

            public string source_collection { get; set; }

            public string target { get; set; }

            public string operation { get; set; }

            public int priority { get; set; }

            public string channel { get; set; }

            public string rule_origin { get; set; }

            public string process_context { get; set; }

            public string operation_type { get; set; }

            public DateTime effective_date { get; set; }

            public string package_type_id { get; set; }

            public DateTime expiration_date { get; set; }

            public string rule_description { get; set; }

            public bool override_initial_selectable { get; set; }

            public bool source_is_contract { get; set; }
        }

        public class Mixmatch
        {
            public string source_sku { get; set; }

            public string target_sku { get; set; }

            public string source_category { get; set; }

            public string target_category { get; set; }

            public DateTime effective_date { get; set; }

            public int price { get; set; }

            public int maf { get; set; }

            public string channel { get; set; }

            public string subscriber_segment { get; set; }

            public string red_sales_id { get; set; }

            public int priority { get; set; }

            public DateTime expiration_date { get; set; }

            public string discount_code_sap { get; set; }

            public int pricelist { get; set; }

            public string customer_group { get; set; }

            public List<Mixmatch> mixmatches { get; set; }
        }

        public class Promotion
        {
            public string stack { get; set; }

            public string rule_title { get; set; }

            public string rule_description { get; set; }

            public int priority { get; set; }

            public bool is_promo { get; set; }

            public bool is_active { get; set; }

            public string action { get; set; }

            public string action_scope { get; set; }

            public string action_scope_category { get; set; }

            public string channel { get; set; }

            public string based_on_product { get; set; }

            public string based_on_category { get; set; }

            public string based_on_process_context { get; set; }

            public DateTime effective_date { get; set; }

            public DateTime expiration_date { get; set; }

            public string rule_type { get; set; }

            public bool show_hint_once { get; set; }

            public string message_title { get; set; }

            public string messgae_text { get; set; }

            public string based_on_red_sales_id { get; set; }

            public string package_type_id { get; set; }

            public List<Promotion> promotions { get; set; }
        }

    }
}

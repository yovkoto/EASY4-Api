namespace Light.Easy.Domain.Data
{
    using System.ComponentModel.DataAnnotations.Schema;
    using Light.Easy.Domain.Data.Base;

    public class OsfPropertyMap : BaseEntityCreatedChanged<int>
    {
        public string TargetId { get; set; }

        public int TargetTypeId { get; set; }

        public string SourceId { get; set; }

        public int SourceTypeId { get; set; }

        public int CsType { get; set; }

        public int? PriceTypeId { get; set; }

        // will be used for addtional configs. e.g. multiple options depending on sim.
        public int? ConfigId { get; set; }

        [NotMapped]
        public EConfigType ConfigType
        {
            get { return (EConfigType)(this.ConfigId.HasValue ? this.ConfigId.Value : 0); }
            set { this.ConfigId = (int)value; }
        }

        /// <summary>
        /// used for conditional maps
        /// </summary>
        public int? ParentId { get; set; }

        public int? LogicalLink { get; set; }

        public EOsfMapType TargetType
        {
            get { return (EOsfMapType)this.TargetTypeId; }
            set { this.TargetTypeId = (int)value; }
        }

        public EOsfMapType SourceType
        {
            get { return (EOsfMapType)this.SourceTypeId; }
            set { this.SourceTypeId = (int)value; }
        }

        [NotMapped]
        public ELogicalLinkType LogicalLinkType
        {
            get { return this.LogicalLink.HasValue ? (ELogicalLinkType)this.LogicalLink.Value : ELogicalLinkType.Undefined; }
            set { this.LogicalLink = (int)value; }
        }

        public EOsfContractSummaryType ContractSummaryType
        {
            get { return (EOsfContractSummaryType)this.CsType; }
            set { this.CsType = (int)value; }
        }

        public int Priority
        {
            get
            {
                switch (this.ContractSummaryType)
                {
                    case EOsfContractSummaryType.Discount:
                        return 1;
                    case EOsfContractSummaryType.Fee:
                        return 30;
                    case EOsfContractSummaryType.SetPrice:
                        return 20;
                    default:
                        return 100;
                }
            }
        }

        [NotMapped]
        public EPriceType PriceType
        {
            get { return (EPriceType)(this.PriceTypeId.HasValue ? this.PriceTypeId.Value : 0); }
            set { this.PriceTypeId = (int)value; }
        }

        /// <summary>
        /// PriceArray for CS
        /// </summary>
        [NotMapped]
        public object Prices { get; set; }

        [NotMapped]
        public bool IsCondition
        {
            get
            {
                return this.ContractSummaryType == EOsfContractSummaryType.Conditional
                    || this.ContractSummaryType == EOsfContractSummaryType.ConditionInBasket
                    || this.ContractSummaryType == EOsfContractSummaryType.ConditionInInventory
                    || this.ContractSummaryType == EOsfContractSummaryType.ConditionGroup
                    || this.ContractSummaryType == EOsfContractSummaryType.ConditionActivationType
                    || this.ContractSummaryType == EOsfContractSummaryType.ConditionBusinessCase
                    || this.ContractSummaryType == EOsfContractSummaryType.ConditionOrderTag;
            }
        }

        [NotMapped]
        public bool TargetBoolean
        {
            get
            {
                var b = false;

                if (bool.TryParse(this.TargetId, out b))
                {
                    return b;
                }
                else
                {
                    if (this.TargetId == "1")
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        [NotMapped]
        public bool Linked
        {
            get
            {
                return this.LogicalLinkType != ELogicalLinkType.Undefined;
            }
        }
    }

    public enum ELogicalLinkType
    {
        Undefined = 0,
        Or = 1,
        And = 2
    }

    public enum EOsfMapType
    {
        Undeined = 0,
        Product = 1,
        Option = 2,
        Promotion = 3
    }

    public enum EConfigType
    {
        Undefined = 0,
        OptionMultiplicator = 1
    }

    public enum EConfigTypeProductSubService
    {
        Undefined = 0,
        TivanoMultiPorting = 1
    }

    public enum EPriceType
    {
        Undefined = 0,
        Monthly = 1,
        OneTime = 2,
        Both = 3,
        Discounted = 4
    }

    public enum EOsfContractSummaryType
    {
        Undefined = 0,
        SetPrice = 1,

        /// <summary>
        /// Will append the source to Order object in the Fee area
        /// </summary>
        Fee = 2,
        Bandwidth = 3,

        /// <summary>
        /// Will apply some prices to target, but will be not visible
        /// </summary>
        Discount = 4,

        /// <summary>
        /// Will overwrite the price of target
        /// </summary>
        OverwritePrice = 5,

        /// <summary>
        /// Will append the Source option if the target is already in basket
        /// </summary>
        AddOptionToBasketIfTargetInBasket = 6,

        /// <summary>
        ///     Add fee to basket - used for conditional maps
        /// </summary>
        ConditionalFee = 202,

        /// <summary>
        ///     Add option to basket - used for conditional maps
        /// </summary>
        ConditionalOption = 106,

        /// <summary>
        /// Will try to remove all items inside ; searated list from fees, hardware, options
        /// </summary>
        RemoveAnyItem = 206,

        /// <summary>
        /// We look in this case in pcat for dynamic SKUs e.g. {skoSource}dK{TariffId}{SubId}
        /// </summary>
        DiscountDynamicOptionSelected = 104,

        /// <summary>
        /// Same as 104, but the discount is not added to order. Instead of it we add a virtual option with the discount settings. Discount is applied to tariff.
        /// </summary>
        DiscountDynamicOptionSelectedLeaveAsOption = 204,

        /// <summary>
        /// Discount will be applied to target, and an virtual option with the info will be added
        /// </summary>
        DiscountAsOption = 304,

        /// <summary>
        /// In the cases where Maf > 0 but the slidingPrice has highr priority => slidingprices will be taken for the CS.
        /// </summary>
        PreferSlidingPrice = 305,

        /// <summary>
        /// virtual Discount
        /// VF will gift its new customers with free hardware for the first X months on pcat. This is why we add this discount to the summary.
        /// </summary>
        DiscountToHardware = 307,

        /// <summary>
        /// Add discount to xml
        /// </summary>
        DiscountAsDiscount = 404,

        /// <summary>
        /// Like 304 but the oposite rules for prices
        /// </summary>
        GoodyAsDiscount = 504,

        DiscountPercent = 604,

        // 2021-12-15 m not needed
        // DiscountDynamicAllways = 1004,
        HardwareNonDiscount = 904,

        /// <summary>
        /// This type will be applied after all other mappings are done
        /// Will reset the price for an option to 0, for the period of Source e.g.
        /// if period ot source is 6 then the prices for target will be
        /// 1-6 0EUR, 7-END value of target
        /// </summary>
        ApplyPeriodShiftFromSource = 105,

        /// <summary>
        /// This one will check for a specific sourceId prefix inside the IB options and if
        /// necessarry will apply the one which is appropriate for the current tariff. If no
        /// option is availabel for it -> the one delivered will be removed
        /// </summary>
        ExistingCustomerGigaKombi = 7,

        /// <summary>
        /// in multisimbooking if smartech oneNumber is booked we need to add 3 services, otherwise only 1 https://lightds.atlassian.net/browse/EPS-471
        /// </summary>
        // SmartTechIsBookedSkipDiscount = 8,

        /// <summary>
        /// replace default activation fee if exists, or add the activationfee for OneNumber. In this case the targetid contains ";" separated activationTypes
        /// </summary>
        // FeeForcedOneNumber = 102,

        /// <summary>
        /// dummy
        /// </summary>
        Conditional = 1000,

        /// <summary>
        /// if the basket (selection UI) contains one of the tariffs listed in the map.sourceid (e.g. "SM2L;SM3L;ETC")
        /// </summary>
        ConditionInBasket = 1001,

        /// <summary>
        /// if the inventory for the current msisdn contains one of the items listed in the map.sourceid (e.g. "SM2L;SM3L;ETC")
        /// </summary>
        ConditionInInventory = 1002,

        /// <summary>
        /// Grouping map to collect sub-maps for true-fals paths
        /// </summary>
        ConditionGroup = 1003,

        /// <summary>
        /// if current order contains one of the activationtypes listed in the map.sourceid (e.g. "1;2;2048")
        /// </summary>
        ConditionActivationType = 1004,

        /// <summary>
        /// if current order contains one of the businescases listed in the map.sourceid (e.g. "1;2;2048")
        /// </summary>
        ConditionBusinessCase = 1005,

        /// <summary>
        /// Checks if the order has a value inside the TAGS
        /// </summary>
        ConditionOrderTag = 1006,
    }
}

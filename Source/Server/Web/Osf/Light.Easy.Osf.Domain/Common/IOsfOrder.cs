namespace Light.Easy.Osf.Domain.Common
{
    using Light.Easy.Domain.Data;
    using Light.Easy.Osf.Domain.DocumentModels;
    using System;
    using System.Collections.Generic;
    using static Light.Easy.Domain.Common.Constants;

    public enum EOsfContainerType
    {
        undefined,
        Fixed,
        Cable,
        Mobile
    }

    public interface IOsfContainer
    {
        IOsfContainer Create(Action<IOsfContainer> apply);

        IOsfOrder GetOrder();

        string OrderNumber { get; set; }
    }

    public interface IOsfOrder
    {
        PriceInfoType Totals { get; set; }

        void AddProduct(IOsfProduct product);

        IEnumerable<IOsfProduct> GetProducts();

        IEnumerable<IOsfDiscount> GetDiscounts();

        void AddHardware(IOsfHardware hardware);

        IEnumerable<IOsfHardware> GetHardware();

        IEnumerable<IOsfFee> GetFees();

        void RemoveFees();

        void Remove(IList<string> ids);

        void AddFee(IOsfFee fee);

        void AddDiscount(IOsfDiscount discount);

        PriceArray Prices { get; set; }

        IOsfWithPrice Find(string tariff, string key);
    }

    public interface IOsfFee
    {
        string Name { get; set; }

        decimal Price { get; set; }

        string TechType { get; set; }
    }

    public interface IOsfHardware : IOsfItem, IOsfWithPrice, IOsfTechType, IOsfWithRuntime
    {
        // string ItemNo { get; set; }
    }

    public interface IOsfOption : IOsfItemWithFeature, IOsfWithPrice, IOsfTechType
    {
    }

    public interface IOsfItem
    {
        string Name { get; set; }

        string Key { get; set; }

        List<OsfPropertyMap> DynamicMaps { get; set; }
    }

    public interface IOsfItemWithFeature : IOsfItem
    {
        string[] Feature { get; set; }
    }

    public interface IOsfWithRuntime
    {
        RuntimeType MinimumRuntime { get; set; }
    }

    public interface IOsfWithPrice : IOsfTechType
    {
        PriceInfoType PriceInfo { get; set; }

        PriceArray PricesOriginal { get; set; }

        PriceArray Prices { get; set; }
    }

    public interface IOsfTechType
    {
        string TechType { get; set; }
    }

    public interface IOsfTariff
    {
    }

    public interface IOsfProduct : IOsfItemWithFeature, IOsfWithPrice, IOsfTechType, IOsfWithRuntime
    {
        RuntimeType CancellationPeriod { get; set; }

        void AddOption(IOsfOption option);

        void SetBandwidth(OsfBandWidth bandwidth);

        IEnumerable<IOsfOption> GetOptions();

        void RemoveOption(string id);

        RuntimeType AutomaticProlongation { get; set; }

        EOsfContainerType ContainerType { get; }
    }

    public interface IOsfBandwidth
    {
        void SetBandwidth(OsfBandWidth bandwidth);
    }

    public interface IOsfBandwidthDynamic
    {
        void SetBandwidth(MobileProductTypeBandwidth bandwidth);
    }

    public class OsfBandWidth
    {
        public decimal UpMin { get; set; }

        public decimal UpMax { get; set; }

        public decimal UpAvg { get; set; }

        public decimal DownMin { get; set; }

        public decimal DownMax { get; set; }

        public decimal DownAvg { get; set; }

        public BandwidthUnitType Unit { get; set; }

        public decimal ThrottleUpMax { get; set; }

        public decimal ThrottleDownMax { get; set; }

        public BandwidthUnitType ThrottleUnit { get; set; }
    }

    public class OSFBookedContractCategory
    {
        public static string MobilePostpaid = "Mobile_Postpaid";
        public static string MobilePrepaid = "Mobile_Prepaid";
        public static string KabelKIP = "Cable_Internet_Phone";
        public static string KabelTV = "Cable_TV";
        public static string KabelIndep = "Cable_Independent";
        public static string DSL = "Fixed";

        public static string GetBrandId(string productLine)
        {
            if (productLine == MobilePostpaid || productLine == MobilePrepaid)
            {
                return BrandKeys.Vodafone;
            }
            else if (productLine == KabelKIP || productLine == KabelTV || productLine == KabelIndep)
            {
                return BrandKeys.Cable;
            }
            else
            {
                return BrandKeys.Dsl;
            }
        }
    }

    public class OSFProductInventoryCategory
    {
        public static string Tariff = "Tariff";
        public static string Hardware = "Hardware";
        public static string Option = "Option";
        public static string Discount = "Dsicount";
        public static string Goody = "Goody";
    }

    public class OSFGigakombiEligibilityContextType
    {
        public static string ExistingContract = "ILSBLU";
        public static string NewContract = "ACQ";
    }

    public interface IOsfDiscount : IOsfItem, IOsfWithPrice
    {
    }
}

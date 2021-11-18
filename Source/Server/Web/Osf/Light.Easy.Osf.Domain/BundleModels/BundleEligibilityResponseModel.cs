namespace Light.Easy.Osf.Domain.BundleModels
{
    using System.Collections.Generic;
    using Light.Easy.Osf.Domain.InstalledBaseModels;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class BundleEligibilityResponseModel
    {
        public bool isBundleEligible { get; set; }

        public IEnumerable<BundleDetail> bundleDetails { get; set; }

        public IEnumerable<OfferContainerResponse> offerContainer { get; set; }
    }

    public class BundleDetail
    {
        public string bundleType { get; set; }
        public IEnumerable<int> offerContainerIds { get; set; }
    }

    public class ProductPrice
    {
        public double price { get; set; } //number floating format

        public int tax { get; set; }// % not up to 100

        public string priceType { get; set; }

        public string billingFrequency { get; set; }

        public int startPeriod { get; set; }

        public int endPeriod { get; set; }//number maybe days

        public IEnumerable<Characteristic> characteristic { get; set; }
    }

    public class Characteristic
    {
        public string name { get; set; }

        public string value { get; set; }
    }

    public class ProductOffering
    {
        /// <summary>
        /// will contain the easy l_key value corresponding to the osfMap in prod, hardware or service
        /// </summary>
        public string easyKey { get; set; }

        public string action { get; set; }

        public string id { get; set; }

        public string name { get; set; }

        public string category { get; set; }

        public string attributeSet { get; set; }

        public string packageTypeId { get; set; }

        public int vat { get; set; }//% not up to 100

        public string stack { get; set; }

        public string status { get; set; }

        public bool contractSummaryVisibility { get; set; }

        public object productVisibility { get; set; }//

        public string summaryText { get; set; }

        public string minimumContractPeriod { get; set; }

        public string minimumContractPeriodUnits { get; set; }//

        public string noticePeriod { get; set; }

        public string noticeUnits { get; set; }

        public string automaticProlongation { get; set; }

        public string automaticProlongationUnit { get; set; }

        public string bandwidthUpstreamMin { get; set; }

        public string bandwidthUpstreamMax { get; set; }

        public string bandwidthUpstreamAvg { get; set; }

        public string bandwidthDownstreamMin { get; set; }

        public string bandwidthDownstreamMax { get; set; }

        public string bandwidthDownstreamAvg { get; set; }

        public string bandwidthUnit { get; set; }

        public string throttleUpstreamMax { get; set; }

        public string throttleDownstreamMax { get; set; }

        public string throttleBandwidthUnit { get; set; }

        public IEnumerable<ProductPrice> productPrice { get; set; }

        public IEnumerable<Characteristic> characteristic { get; set; }

    }

    public class OfferContainerResponse
    {
        public int id { get; set; }// number

        public string productLineCategory { get; set; }

        public string processContext { get; set; }

        public string partyId { get; set; }

        public string tariff { get; set; }

        public IEnumerable<string> possibleTariffs { get; set; }

        public IEnumerable<ProductOffering> productOffering { get; set; }
    }
}

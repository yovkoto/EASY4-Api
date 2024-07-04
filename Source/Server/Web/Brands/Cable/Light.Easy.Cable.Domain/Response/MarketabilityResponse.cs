namespace Light.Easy.Cable.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using System.Collections.Generic;

    public class MarketabilityResponse : CableBaseResponse, IApiResponse<MarketablityResponseRaw>
    {
        // Marketability IApiResponse<Marketability>.Data { get; set; }
        MarketablityResponseRaw IApiResponse<MarketablityResponseRaw>.Data { get; set; }
    }

    public class MarketablityResponseRaw : BaseModelContext<string>, IContainsError
    {
        public bool digitalMarketability { get; set; }

        public bool selfInstall { get; set; }

        public bool regionalSalesPartnerPresent { get; set; }

        public MarketabilityInfo digital { get; set; }

        public MarketabilityInfo analog { get; set; }

        public MarketabilityInfo internet { get; set; }

        public MarketabilityInfo cableIndependent { get; set; }

        public BuildingInformation buildingInformation { get; set; }
    }

    public class BuildingInformation
    {
        public string ObjectCategory { get; set; } = null;

        public string ObjectCategoryPresentationText { get; set; } = null;

        public bool HasAnalogPreRequisite { get; set; } = false;

        public string ObjectType { get; set; } = null;

        public string NvType { get; set; } = null;

        public string ContractType { get; set; } = null;

        public FutureContractChange FutureContractChange { get; set; } = new FutureContractChange();
    }

    public class FutureContractChange
    {
        public string CurrentContractCancellationDate { get; set; } = null;

        public string FutureContractStartDate { get; set; } = null;

        public string FutureObjectCategory { get; set; } = null;

        public string FutureObjectCategoryPresentationText { get; set; } = null;

        public List<string> FutureFlags { get; set; } = new List<string>();
    }

    public class MarketabilityInfo
    {
        /// <summary>
        /// DISALLOWED  The respective service category is not available.
        /// DIRECT_SALE The respective service category is available.
        /// PROSPECT_ONLY   “Interessent”, customers can register as prospect, so that they are informed if the service category becomes available.
        /// CONDITIONAL_SALE    “Bestellung unter Vorbehalt”. Vodafone will accept orders in this service category, but cannot promise whether they can be fulfilled.
        /// PRESALE The service category will be available in the near future. Orders are accepted, but might be cancelled later. Vodafone will inform the customer about whether the order can be accepted or not.
        /// </summary>
        public string marketabilityFlag { get; set; }

        public string marketabilityText { get; set; }

        /// <summary>
        /// KDG Vodafone Deutschland (former Kabeldeutschland) provides these services. For cableIndependent, the provider is always KDG.
        /// UME Vodafone West (former Unitymedia) provides these services.
        /// </summary>
        public string networkProvider { get; set; }
    }
}

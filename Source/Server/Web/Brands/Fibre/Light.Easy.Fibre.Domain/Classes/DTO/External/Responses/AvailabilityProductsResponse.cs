namespace Light.Easy.Fibre.Domain.Classes.DTO.External.Responses
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Fibre.Domain.Enumerations;
    using Light.Easy.Tivano.Domain.Response;

    public class AvailabilityProductsResponse :
        TivanoBrandServiceClientBaseResponse,
        IApiResponse<AvailabilityResponseRaw>,
        IApiAfterApply
    {
        public new AvailabilityResponseRaw Data { get; set; }

        public void ApplyAfter(IApiRequest request)
        {
        }
    }

    public class AvailabilityResponseRaw : IContainsError
    {
        public List<ProductsWithDetail> ProductsWithDetails { get; set; }

        public EasyException Error { get; set; }

        public object Context { get; set; }

        public void AppendError(EasyException error)
        {
            Error = error;
        }
    }

    public class ProductsWithDetail
    {
        public Dictionary<string, object> Properties
        {
            get
            {
                return new Dictionary<string, object>()
                {
                    { nameof(Sku), Sku }
                };
            }
        }

        public string Sku { get; set; }

        public string address { get; set; }

        public Bandwidth bandwidth { get; set; }

        //public BasePrice basePrice { get; set; }

        public ContractDuration contractDuration { get; set; }

        public string availabilityIndicator { get; set; }

        public string rolloutStatus { get; set; }

        public string rolloutEndMonth { get; set; }

        public string productSalesPhase { get; set; }

        public string accessSupplier { get; set; }

        public string projectReference { get; set; }

        public bool csRequired { get; set; }

        public List<string> description { get; set; }

        public List<Detail> details { get; set; }

        public DateTime expires { get; set; }

        [XmlElement(ElementName = "base-price")]
        public BasePrice basePrice { get; set; }

        public string id { get; set; }

        public string name { get; set; }

        public string vo { get; set; }

        [XmlText]
        public ProductCategories productCategory { get; set; }
    }

    public class Bandwidth
    {
        public BandwidthDownstream downstream { get; set; }

        public BandwidthDownstream upstream { get; set; }
    }

    public class BandwidthDownstream
    {
        public decimal maximum { get; set; }

        public decimal minimum { get; set; }

        public decimal typical { get; set; }
    }

    public class BasePrice
    {
        public decimal monthly { get; set; }

        public decimal onetime { get; set; }

        public List<string> usedsku { get; set; }

        public List<PriceVariable> variables { get; set; }
    }

    public class PriceVariable
    {
        public int from { get; set; }

        public decimal price { get; set; }
    }

    public class ContractDuration
    {
        public int cancellation { get; set; }

        public int minimum { get; set; }

        public string unit { get; set; }
    }

    public class Detail
    {
        public string key { get; set; }

        public int maxOccurs { get; set; }

        public List<DetailValue> values { get; set; }
    }

    public class DetailValue
    {
        public string id { get; set; }

        public string name { get; set; }

        public PriceValue price { get; set; }

        public List<Require> requires { get; set; }
        public List<Disallow> disallows { get; set; }

        public bool showInContractSummary { get; set; }

        public string sku { get; set; }

        public string type { get; set; }
    }

    public class PriceValue
    {
        public decimal monthly { get; set; }

        public decimal onetime { get; set; }
    }

    public class Dependency
    {
        public string key { get; set; }

        public List<string> values { get; set; }
    }

    // Left as separate classes in case at some future point
    // there is a structural difference.
    public class Require : Dependency { }

    public class Disallow : Dependency { }
}

namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Models;
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;

    [DebuggerDisplay("Product: {Id} inosf {OsfKey}")]
    public class ProductDTO : Base.BaseModelBooking<string>, IMapFrom<Product>, IContainsError, IHasOsfKey
    {
        public string OsfKey { get; set; }

        public string Key { get; set; }

        public EBusinessCase BusinessCases { get; set; }

        public ECreditDebitType CreditDebitType { get; set; }

        public List<HardwareDTO> Hardware { get; set; }

        /// <summary>
        ///  v.g. used in brand prep for the UI - pr-sub-ser compressed logic.
        /// </summary>
        public List<ActivationProductSubJson> Subs { get; set; }

        /// <summary>
        /// used for custoemr activites
        /// </summary>
        public bool Hashw { get; set; }

        /// <summary>
        /// Contains a list with hardware contracts for the customer after login.
        /// </summary>
        public List<HardwareContractDTO> HardwareContracts { get; set; }

        public List<OptionDTO> Options { get; set; }

        // public List<PropertyDTO> Properties { get; set; }

        /// <summary>
        /// in case of otelo
        /// - true if all condtions are meet, otherweise should be filled with epm products so they are not missing in the ui
        /// </summary>
        public bool Bookable { get; set; }

        /// <summary>
        /// comming from kabelAPI it will help us differentiate kabel from unity product
        /// </summary>
        public string BusinessUnitId { get; set; }

        /// <summary>
        ///
        /// </summary>
        public int CategoryId { get; set; }

        public int FamilyId { get; set; }

        // can be used for mnp
        public bool Mnp { get; set; }

        /// <summary>
        /// For otelo
        /// for which activationtypes is the product bookable
        /// </summary>
        public EActivationType ActivationType { get; set; }

        [JsonIgnore]
        public List<string> HardwareIds
        {
            get
            {
                if (this.Hardware == null)
                {
                    return new List<string>();
                }

                return this.Hardware.Select(x => x.Id).ToList();
            }
        }

        [JsonIgnore]
        public bool IsCurrent { get; set; }

        [JsonIgnore]
        public IEnumerable<BookableConditionDTO> Conditions { get; set; }

        [JsonIgnore]
        public bool TariffChangePossible { get; set; }

        // [JsonIgnore]
        public bool ChangeTariffFlag { get; set; }

        // [JsonIgnore]
        // public EProductCategory Category
        // {
        //    get { return (EProductCategory)this.CategoryId; }
        //    set { this.CategoryId = (int)value; }
        // }
        [JsonIgnore]
        public bool RenewContractFlag { get; set; }

        public string BrandId { get; set; }

        public string Msisdn { get; set; }

        public int Index { get; set; }
        public string Sub { get; set; }
        public List<string> Services { get; set; }
        public string SerialNumber { get; set; }
        public int MinimumContractDuration { get; set; }
        public string VoiceProductOfferingOccurrence { get; set; }
        public string InternetFlatProductOfferingOccurrence { get; set; }
        public string HardwareProductOfferingOccurrence { get; set; }
        public string SecurityProductOfferingOccurrence { get; set; }
        public bool? MasteredInAo { get; set; }
        public string LineType { get; set; }

        public List<string> GetOptionIds() =>
            this.Options == null ? new List<string>() : this.Options.Select(x => x.Id).ToList();

        public bool HasOption(string id) =>
            this.Options != null && this.Options.Where(x => x.Id == id).Count() > 0;

        public bool HasOptionOsf(string id) =>
            this.Options != null && this.Options.Where(x => x.OsfKey == id).Count() > 0;

        public List<string> GetOsfKeys(bool combineHardware = false)
        {
            List<string> res = new List<string>();

            // combine product and ahrdware
            if (combineHardware && this.Hardware != null)
            {
                res.AddRange(this.Hardware.Select(x => this.OsfKey + x.OsfKey).ToList());
            }
            else
            {
                res.Add(this.OsfKey);

                if (this.Hardware != null)
                {
                    res.AddRange(this.Hardware.Select(x => x.OsfKey).ToList());
                }
            }

            if (this.Options != null)
            {
                res.AddRange(this.Options.Select(x => x.OsfKey).ToList());
            }

            return res;
        }
    }

    /// <summary>
    /// used for otelo
    /// </summary>
    public class BookableConditionDTO
    {
        [JsonProperty(PropertyName = "includes_hardware")]
        public bool IncludesHardware { get; set; }

        [JsonProperty(PropertyName = "requires_contract_renewal")]
        public bool RequiresContractRenewal { get; set; }

        [JsonProperty(PropertyName = "transfer_fee")]
        public int? TransferFee { get; set; }

        [JsonProperty(PropertyName = "realization_date")]
        public string RealizationDate { get; set; }
    }
}

namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Models.DTO.Booking;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;

    public class ContractDTO : BaseModelContext<int>, IContainsError
    {
        /// <summary>
        /// Will contain the source brand of the previous custoemr contract. For crossselling. It's not a part of the db-context.
        /// </summary>
        public string BrandId { get; set; }

        /// <summary>
        /// new property so its not scipped.
        /// </summary>
        [JsonProperty("created")]
        public override DateTime Created { get; set; }

        public string ContractId { get; set; }

        public string Msisdn { get; set; }

        /// <summary>
        /// used for otelo to store the unique id of the remote activation.
        /// </summary>
        public string RemoteProcessId { get; set; }

        public string RemoteCustomerId { get; set; }

        public Guid? OrderId { get; set; }

        public DateTime? ContractStartDate { get; set; }

        public string ContractPeriod { get; set; }

        public ProductDTO BookedProduct { get; set; }

        public List<ProductDTO> BookableProducts { get; set; }

        /// <summary>
        /// if customer is PUA then we dont have hardware, options should be delivered here.
        /// </summary>
        public List<OptionDTO> BookableOptions { get; set; }

        public IEnumerable<DocumentDTO> Documents { get; set; }

        public ConsumptionDTO Consumption { get; set; }

        /// <summary>
        /// will hold information what is bookable for existing customer
        /// for Vf the NBAs.
        /// </summary>
        public List<CustomerActivityDTO> Actions { get; set; }

        public TopupDTO Topup { get; set; }

        public string ExternalId { get; set; }

        /// <summary>
        /// 2023-08-30 sm => added for Ds.
        /// </summary>
        public CustomerDTO Customer { get; set; }

        public PhoneNumber ContactMediumFestnetzNumber { get; set; }

        public PhoneNumber ContactMediumNumber { get; set; }

        public CustomerContractDismissalCancellationDTO CustomerContractDismissalCancellation { get; set; }
    }

    public class CustomerContractDismissalCancellationDTO
    {
        public bool ContractDismissal { get; set; }

        public PossibleDismissalDTO PossibleDismissal { get; set; }

        public PendingDismissalDTO PendingDismissal { get; set; }
    }

    public class PossibleDismissalDTO
    {
        public PossibleDismissalReasonDTO[] PossibleDismissalReasons { get; set; }

        public DateOnly NextPossibleDismissalDate { get; set; }
    }

    public class PossibleDismissalReasonDTO
    {
        public string Description { get; set; }

        public string ReasonKey { get; set; }
    }

    public class PendingDismissalDTO
    {
        public DateOnly DismissalDate { get; set; }
    }
}

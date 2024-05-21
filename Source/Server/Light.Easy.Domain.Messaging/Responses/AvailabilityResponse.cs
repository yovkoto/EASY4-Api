namespace Light.Easy.Domain.Messaging.Responses
{
    using System;
    using System.Collections.Generic;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Base;

    public class AvailabilityResponse : CollectableResponse<AvailabilityBrand>
    {
        public Guid CorrelationId { get; set; }

        public Address Address { get; set; }
    }

    public class AvailabilityBrand : BaseModelWithError<string>, IBusCorrelation, IHasRequestStatus
    {
        public AvailabilityBrand(string id)
        {
            this.Id = id;
            this.Status = ERequestStatus.Running;
        }

        public ERequestStatus Status { get; set; }

        public List<AvailabilityProduct> Products { get; set; }

        public Guid CorrelationId { get; set; }

        /// <summary>
        /// Additional information such as : marketability, avilabilityMessages and so on.
        /// </summary>
        public object AdditionalConfig { get; set; }

        public AvailabilityBrand AutoStatus()
        {
            if (Status != ERequestStatus.Running)
            {
                return this;
            }

            if (Error != null)
            {
                Status = ERequestStatus.Failed;
            }
            else if (Products != null)
            {
                Status = ERequestStatus.Done;
            }

            return this;
        }
    }

    /// <summary>
    /// Base class for all availability products.
    /// </summary>
    public class AvailabilityProduct : AvailabilityEntity<string>
    {
        public Dictionary<string, object> Properties { get; set; }
    }

    /// <summary>
    /// Converged class for cable.
    /// </summary>
    public class AvailabilityElement : AvailabilityEntity<string>
    {

        /// <summary>
        /// Will be used for Cable device or option.
        /// </summary>
        public EAvailabilityElementType Type { get; set; }
    }

    public class AvailabilityEntity<T> : BaseModel<T>
    {
        /// <summary>
        /// If an option is clicked in the UI it will get this value in Selected. Not allways true. Used for cable.
        /// </summary>
        public static readonly string SelectedUser = "user";

        /// <summary>
        /// Represents an option sleected automatically by the remote system.
        /// </summary>
        public static readonly string SelectedSystem = "system";

        public List<AvailabilityElement> Elements { get; set; }

        // only for cable.
        public string Selected { get; set; }

        public bool? Available { get; set; }

        public bool? Mandatory { get; set; }

        public string BusinessUnitId { get; set; }

        public string ProductCode { get; set; }

        public bool? IsAllowedByPreconditions { get; set; }
    }

    public enum EAvailabilityElementType
    {
        Undefined = 0,
        Hardware = 1,
        Service = 2
    }
}

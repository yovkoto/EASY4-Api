namespace Light.Easy.Domain.Messaging.Responses
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Linq;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Base;
    using Light.Easy.Domain.Messaging.Models;

    public class AvailabilityResponse : Collectable<AvailabilityBrand>
    {
        public Guid CorrelationId { get; set; }

        public Address Address { get; set; }

        public bool IsDone
        {
            get
            {
                if (this.Collection != null)
                {
                    return this.Collection.Count == this.Collection.Where(x => x.Value.Status == ERequestStatus.Failed || x.Value.Status == ERequestStatus.Done).Count();
                }

                return false;
            }
        }
    }

    public class AvailabilityBrand : BaseModelWithError<string>, IBusCorrelation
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
            if (this.Status == ERequestStatus.Running)
            {
                if (this.Error != null)
                {
                    this.Status = ERequestStatus.Failed;
                }
                else if (this.Products != null)
                {
                    this.Status = ERequestStatus.Done;
                }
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

        public new List<AvailabilityElement> Elements { get; set; }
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

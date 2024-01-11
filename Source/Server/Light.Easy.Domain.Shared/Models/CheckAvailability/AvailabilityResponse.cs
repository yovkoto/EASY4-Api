namespace Light.Easy.Domain.Shared.Models.CheckAvailability
{
    //using Light.Easy.Domain.Common.Enums;
    //using Light.Easy.Domain.Shared.Models.Base;
    //using System;
    //using System.Collections.Generic;
    //using System.Text;

    //public class AvailabilityResponse
    //{
    //    public List<AvailabilityBrand> Brands { get; set; }

    //    public Guid CorrelationId { get; set; }
        
    //    public Address Address { get; set; }
    //}

    //public class AvailabilityBrand : BaseModelWithError<string>
    //{
    //    public AvailabilityBrand(string id)
    //    {
    //        this.Id = id;

    //        this.Status = ERequestStatus.Running;
    //    }

    //    public ERequestStatus Status { get; set; }

    //    public List<AvailabilityProduct> Products { get; set; }

    //    public Guid CorrelationId { get; set; }

    //    /// <summary>
    //    /// Additional information such as : marketability, avilabilityMessages and so on.
    //    /// </summary>
    //    public object AdditionalConfig { get; set; }
    //}

    ///// <summary>
    ///// Base class for all availability products.
    ///// </summary>
    //public class AvailabilityProduct : BaseModel<string>
    //{
    //    public Dictionary<string, object> Properties { get; set; }

    //    public List<AvailabilityElement> Elements { get; set; }
    //}

    ///// <summary>
    ///// Converged class for cable.
    ///// </summary>
    //public class AvailabilityElement : BaseModel<string>
    //{
    //    /// <summary>
    //    /// If an option is clicked in the UI it will get this value in Selected. Not allways true. Used for cable.
    //    /// </summary>
    //    public static readonly string SelectedUser = "user";

    //    /// <summary>
    //    /// Represents an option sleected automatically by the remote system.
    //    /// </summary>
    //    public static readonly string SelectedSystem = "system";

    //    public List<AvailabilityElement> Elements { get; set; }

    //    public string Selected { get; set; }

    //    public bool? Available { get; set; }

    //    public bool? Mandatory { get; set; }

    //    /// <summary>
    //    /// Will be used for Cable device or option.
    //    /// </summary>
    //    public EAvailabilityElementType Type { get; set; }
    //}

    //public enum EAvailabilityElementType
    //{ 
    //    Undefined = 0,
    //    Hardware = 1,
    //    Service = 2
    //}
}
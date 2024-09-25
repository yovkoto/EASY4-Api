namespace Light.Easy.Domain.Common.Enums
{
    public enum EHomeType
    {
        Undefined = 0,
        DetachedHouse = 1,
        AppartmentHouse = 2,
        CommercialBuilding = 3
    }

    public class EHomeTypeDefault
    {
        /// <summary>
        /// Gets einfamilienhaus.
        /// </summary>
        public static string House { get; private set; } = "EFH";

        /// <summary>
        /// Gets mehrfamilienhaus.
        /// </summary>
        public static string Apartment { get; private set; } = "MFH";
    }

    public class EOwnerStatus
    {
        public static string Owner { get; private set; } = "Eigentümerstatus";
        public static string Renter { get; private set; } = "Mieter";
        public static string PartOwner { get; private set; } = "Teileigentümer";
    }
}

namespace Light.Easy.Domain.Common.Enums
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public enum EHomeType
    {
        Undefined = 0,
        DetachedHouse = 1,
        AppartmentHouse = 2
    };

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
}

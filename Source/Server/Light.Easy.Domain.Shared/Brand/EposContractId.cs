namespace Light.Easy.Domain.Shared.Brand
{
    using Light.Easy.Domain.Common;
    using System;

    public enum EEposRequestType
    {
        undefined = 0,
        /// <summary>
        /// BNT - new customer
        /// </summary>
        printBnt = 1,
        activateBnt = 2,
        /// <summary>
        /// VVL - contract prolongation, TW - change tariff, for VF - the same 
        /// </summary>
        printVvl = 3,
        activateVvl = 4,
        printOption = 5,
        activateOption = 6,
        login = 7,

        dslPrint = 50,
        dslActivate = 51,
        dslLogin = 57
    }

    public class EposContractId
    {
        /// <summary>
        /// Will generate the unique contractid for the given usernamer and type e.g. whole id with requestCounter on the end ({761221175000}{99999999021}-{02}_{000}) = 30 length
        /// </summary>
        /// <param name="username">Username of the executing context</param>
        /// <param name="type">The type of the request <see cref="EEposRequestType"/></param>
        /// <returns>String ({761221175000}{99999999021}-{02})</returns>
        public static string Generate(string username, EEposRequestType type) => $"{EposContractId.GetOrderId(username)}-{((int)type).ToString("D2")}";

        public static string GetOrderId(string username) => $"{DateTime.Now.ToString(Defaults.EposOrderDate)}{username.Replace("-", string.Empty)}";

        public static string GetOrderId(DateTime date, string username) => $"{date.ToString(Defaults.EposOrderDate)}{username.Replace("-", string.Empty)}";

        /// <summary>
        /// Geenrates unique order id.
        /// </summary>
        /// <param name="date">Date of order.</param>
        /// <param name="username">Current principal.</param>
        /// <param name="index">Some unique index.</param>
        /// <returns>Order ID in format: yyMMddHHmm{index}.</returns>
        public static string GetOrderId(DateTime date, string username, int index) => $"{string.Format(date.ToString(Defaults.EposOrderDateIndexed), index.ToString("D2"))}{username.Replace("-", string.Empty)}";
    }
}

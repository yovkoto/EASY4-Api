namespace Light.Easy.Domain.Shared.Brand
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public enum EEposRequestType
    {
        undefined = 0,
        print = 1,
        activate = 2,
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
        public static string Generate(string username, EEposRequestType type) => $"{DateTime.Now.ToString("yyMMddHHmmss")}{username.Replace("-", string.Empty)}-{((int)type).ToString("D2")}";
    }
}

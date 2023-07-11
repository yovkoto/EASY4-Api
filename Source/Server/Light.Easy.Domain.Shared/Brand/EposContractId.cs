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
        public static string Generate(string username, EEposRequestType type) => $"{DateTime.Now.ToString("yyMMddHHmmss")}{username.Replace("-", "")}{((int)type).ToString("D2")}";
    }
}

namespace Light.Easy.Web.Otelo.Domain.Enums
{
    using System.Collections.Generic;

    public enum MnpStatus
    {
        Final,
        Pending
    }

    public static class Mnp
    {
        public static Dictionary<MnpStatus, string> MnpStatusMap = new Dictionary<MnpStatus, string>
        {
            { MnpStatus.Final, "Final" },
            { MnpStatus.Pending, "Pending" }
        };
    }
}

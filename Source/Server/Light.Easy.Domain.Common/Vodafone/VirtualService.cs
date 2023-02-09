namespace Light.Easy.Domain.Common.Vodafone
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public static class VirtualService
    {
        public static string GetBase(string input) =>
            input != null && input.IndexOf("!") > 0 ? input.Substring(0, input.IndexOf("!")) : input;

        public static bool AreEqual(string first, string second) => VirtualService.GetBase(first) == VirtualService.GetBase(second);
    }
}

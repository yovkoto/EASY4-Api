namespace Light.Easy.Domain.Common.Utils.Password
{
    using System;
    using System.Collections.Generic;

    public static class PasswordPenalties
    {
#if DEBUG
        public static Dictionary<int, TimeSpan> Penalties = new Dictionary<int, TimeSpan>
        {
            { 4, TimeSpan.FromSeconds(4) },
            { 5, TimeSpan.FromSeconds(5) },
            { 6, TimeSpan.FromSeconds(6) },
            { 7, TimeSpan.FromSeconds(7) },
        };
#else
        public static Dictionary<int, TimeSpan> Penalties = new Dictionary<int, TimeSpan>
        {
            {4, TimeSpan.FromSeconds(5)},
            {5, TimeSpan.FromSeconds(10)},
            {6, TimeSpan.FromSeconds(30)},
            {7, TimeSpan.FromSeconds(60)},
        };
#endif
    }
}

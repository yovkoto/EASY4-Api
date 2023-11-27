namespace Light.Easy.Domain.Common.Extensions
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public static class NumericExtensions
    {
        public static int RandomInRange(int start, int end)
        {
            Random r = new Random();

            return r.Next(start, end);
        }
    }
}

namespace Light.Easy.Domain.Common.Extensions
{
    using System;

    public static class NumericExtensions
    {
        public static int RandomInRange(int start, int end)
        {
            Random r = new Random();

            return r.Next(start, end);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Light.Easy.Domain.Common.Extensions
{
    public static class StringExtensions
    {
        private static Random random = new Random();

        public static string RandomString(int length = 16)
        {
            const string chars = "abcdef0123456789";

            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Light.Easy.Domain.Common.Utils
{
    public class MsisdnHelper
    {
        public static string ToGermanMsisdn(string value)
        {
            if (value == null)
                throw new ArgumentNullException("MSISDN should not be null");

            else
            {
                Regex rgx = new Regex("[^0-9]");
                value = rgx.Replace(value, "");

                value = value.Replace(" ", "").Replace("\t", "").Replace("\n", "").Replace("\t", "");

                int first = 0;

                for (int i = 0; i < value.Length; i++)
                {
                    if (value.Substring(i, 1) != "0")
                    {
                        first = i;
                        break;
                    }
                }

                value = value.Substring(first);

                if (value.Length >= 2 && value.Substring(0, 2) != "49")
                {
                    value = "49" + value;
                }

                return value;
            }
        }
    }
}

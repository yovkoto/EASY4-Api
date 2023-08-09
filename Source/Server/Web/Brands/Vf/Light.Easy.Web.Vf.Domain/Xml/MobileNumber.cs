namespace Light.Easy.Web.Vf.Domain.Xml
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    [Serializable]
    public class MobileNumber
    {
        public static List<string> Prefixes =
            //"01511, 01512, 01516, 0151, 01520, 01521, 01522, 01523, 01525, 01526, 01529, 01566, 01570, 01573, 01575, 01577, 01578, 01579, 01590, 0160, 0162, 0163, 0170, 0171, 0172, 0173, 0174, 0175, 0176, 0177, 0178, 0179, 11001, 01502, 01531, 01567, 01505, 01508, 01588, 01556, 01555, 01563"
            //"0151, 01520, 01521, 01522, 01523, 01525, 01526, 01529, 01566, 01570, 01573, 01575, 01577, 01578, 01579, 01590, 0160, 0162, 0163, 0170, 0171, 0172, 0173, 0174, 0175, 0176, 0177, 0178, 0179, 01502, 01531, 01567, 01505, 01508, 01588, 01556, 01555, 01563"
            "0151, 01518, 01520, 01521, 01522, 01523, 01525, 01526, 01529, 01551, 01566, 01570, 01573, 01575, 01577, 01578, 01579, 01590, 0160, 0162, 0163, 0170, 0171, 0172, 0173, 0174, 0175, 0176, 0177, 0178, 0179, 01501, 01502, 01531, 01567, 01505, 01508, 01588, 01556, 01555, 01563"
            .Split(',')
            .Select(x => x.Trim())
            .ToList();

        public string NDC { get; set; }

        public string MSISDN { get; set; }

        //public string Msisdn { get; set; }

        public new string ToString()
        {
            return string.Format("{0} {1}", this.NDC, this.MSISDN);
        }

        public static MobileNumber Parse(string input,
            bool preserveLeadingZero = false,
            bool fitPrefixes = false)
        {
            if (input != null)
            {
                //fix for seprated VF MSISDN 000-11111
                if (input.IndexOf("-") > 0)
                {
                    string[] sa = input.Split('-');
                    var nn = new MobileNumber()
                    {
                        NDC = sa[0],
                        MSISDN = sa[1]
                    };

                    return nn;
                }

                input = input.Replace(" ", "");
                input = input.Trim();

                if (input.StartsWith("49"))
                    input = input.Substring(2);
                if (input.StartsWith("0") && !preserveLeadingZero)
                    input = input.TrimStart('0');
                if (!input.StartsWith("0") && preserveLeadingZero)
                    input = "0" + input;

                var ndc = string.Empty;
                var msisdn = string.Empty;
                var prefixes = preserveLeadingZero ? MobileNumber.Prefixes : MobileNumber.Prefixes.Select(p => p.TrimStart('0'));

                foreach (var prefix in prefixes)
                {
                    var msisdnBeginning = input.Substring(0, prefix.Length);

                    if (msisdnBeginning == prefix && ndc.Length < prefix.Length)
                    {
                        ndc = msisdnBeginning;
                        msisdn = input.Substring(prefix.Length);
                    }
                }

                var n = new MobileNumber()
                {
                    NDC = ndc,
                    MSISDN = msisdn,
                };

                return n;
            }
            else
                throw new ArgumentNullException();
        }

        public string ToString(string separator = "")
        {
            return string.Format("{0}{1}{2}", this.NDC, separator, this.MSISDN);
        }
    }
}

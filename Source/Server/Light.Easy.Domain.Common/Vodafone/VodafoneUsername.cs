namespace Light.Easy.Domain.Common.Vodafone
{
    using Light.Easy.Domain.Shared.Error;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using static Light.Easy.Domain.Common.Constants;

    public class VodafoneUsername
    {
        public string Void { get; set; }

        public string Suffix { get { return iSuffix.ToString("D3"); } }

        int iSuffix;

        public readonly static string Separator = "-";

        public string Username => $"{this.Void}{Separator}{this.Suffix}";

        public static VodafoneUsername Parse(string input)
        {
            var sa = input.Split('-');

            if (sa == null)
                throw new EasyException(ErrorCodes.Internal.InvalidUsername);

            return new VodafoneUsername()
            {
                Void = sa[0],
                iSuffix = sa.Length == 1 ? 0 : int.Parse(sa[1])
            };
        }

        public string Next()
        {
            this.iSuffix++;

            return this.Username;
        }
    }
}

namespace Light.Easy.Domain.Common.Vodafone
{
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Shared.Error;
    using static Light.Easy.Domain.Common.Constants;

    public class VodafoneUsername
    {
        public static readonly string Separator = "-";

        private int iSuffix;

        public string Suffix
        {
            get { return this.iSuffix.ToString("D3"); }
        }

        public string Username => $"{this.Void}{Separator}{this.Suffix}";

        public static VodafoneUsername Parse(string input)
        {
            var sa = input.Split('-');

            if (sa == null)
            {
                throw new EasyException(ErrorCodes.Internal.InvalidUsername);
            }

            return new VodafoneUsername()
            {
                Void = sa[0],
                iSuffix = sa.Length == 1 ? 0 : int.Parse(sa[1])
            };
        }

        public static string Clear(string username) => username.Replace(VodafoneUsername.Separator, string.Empty);

        public static bool IsValidVoid(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return false;
            }

            if (input.Length != 8)
            {
                return false;
            }

            if (!input.IsNumeric())
            {
                return false;
            }

            return true;
        }

        public string Next()
        {
            this.iSuffix++;

            return this.Username;
        }

        public string Void { get; set; }
    }
}

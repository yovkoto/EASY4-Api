namespace Light.Easy.Domain.Shared.Models
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Shared.Error;
    using static Light.Easy.Domain.Common.Constants;

    public class Tel
    {
        public static readonly string Separator = "/";

        public string Country { get; set; }

        public string Prefix { get; set; }

        public string Number { get; set; }

        public ETelType Type { get; set; }

        /// <summary>
        /// used in cable activations
        /// </summary>
        public string CallBackTime { get; set; }

        public override string ToString()
        {
            return string.Format(
                "{0}{1}{2}{3}{4}{5}{6}",
                (int)this.Type,
                Tel.Separator,
                string.IsNullOrEmpty(this.Country) ? string.Empty : this.Country,
                Tel.Separator,
                string.IsNullOrEmpty(this.Prefix) ? string.Empty : this.Prefix,
                Tel.Separator,
                string.IsNullOrEmpty(this.Number) ? string.Empty : this.Number);
        }

        public static Tel GetTel(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return null;
            }

            string[] sa = input.Split(Tel.Separator);

            if (sa.Length != 4)
            {
                throw new EasyException(ErrorCodes.Internal.InvalidTel);
            }

            return new Tel()
            {
                Type = (ETelType)int.Parse(sa[0]),
                Country = string.IsNullOrEmpty(sa[1]) ? null : sa[1],
                Prefix = string.IsNullOrEmpty(sa[2]) ? null : sa[2],
                Number = string.IsNullOrEmpty(sa[3]) ? null : sa[3]
            };
        }
    }
}

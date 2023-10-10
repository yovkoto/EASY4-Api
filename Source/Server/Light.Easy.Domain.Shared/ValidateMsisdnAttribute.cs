namespace Light.Easy.Domain.Shared
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Text.RegularExpressions;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Vodafone;

    public class ValidateMsisdnAttribute : ValidationAttribute
    {
        public EMsisdnValidationType Type { get; set; } = EMsisdnValidationType.All;

        public override bool IsValid(object value)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return false;
            }

            return this.Type switch
            {
                EMsisdnValidationType.Full => this.FullValidationMsisdnIsValid(value.ToString()),
                EMsisdnValidationType.Simple => this.SimpleValidationMsisdnIsValid(value.ToString()),
                EMsisdnValidationType.Easy => this.EasyValidationMsisdnIsValid(value.ToString()),
                EMsisdnValidationType.All => this.AllValidationMsisdnIsValid(value.ToString()),
                _ => this.AllValidationMsisdnIsValid(value.ToString()),
            };
        }

        private bool FullValidationMsisdnIsValid(string msisdn)
        {
            if (msisdn.StartsWith('+'))
            {
                msisdn = msisdn.TrimStart('+');
            }

            var prefixIsValid = this.PrefixIsValid(msisdn[2..], out string actualNumber, false) ||
                                    this.PrefixIsValid(msisdn[3..], out actualNumber, false);
            var actualNumberIsValid = this.ActualNumberIsValid(actualNumber);

            return prefixIsValid && actualNumberIsValid;
        }

        private bool SimpleValidationMsisdnIsValid(string msisdn)
        {
            var prefixIsValid = this.PrefixIsValid(msisdn, out string actualNumber);
            var actualNumberIsValid = this.ActualNumberIsValid(actualNumber);
            return prefixIsValid && actualNumberIsValid;
        }

        private bool EasyValidationMsisdnIsValid(string msisdn)
        {
            var modifiedMsisdn = msisdn.Replace(" ", string.Empty);
            var prefixIsValid = this.PrefixIsValid(modifiedMsisdn, out string actualNumber);
            var actualNumberIsValid = this.ActualNumberIsValid(actualNumber);
            return prefixIsValid && actualNumberIsValid;
        }

        private bool AllValidationMsisdnIsValid(string msisdn)
        {
            return this.FullValidationMsisdnIsValid(msisdn) ||
                this.SimpleValidationMsisdnIsValid(msisdn) ||
                this.EasyValidationMsisdnIsValid(msisdn);
        }

        private bool PrefixIsValid(string msisdn, out string actualNumber, bool withLeadingZero = true)
        {
            actualNumber = string.Empty;
            if (string.IsNullOrWhiteSpace(msisdn))
            {
                return false;
            }

            var prefixes = withLeadingZero ? MobileNumber.Prefixes : MobileNumber.Prefixes.Select(p => p.TrimStart('0'));
            IEnumerable<string> bgPrefixes = new List<string> { "087", "088", "089" };
            bgPrefixes = withLeadingZero ? bgPrefixes : bgPrefixes.Select(p => p.TrimStart('0'));
            prefixes = Enumerable.Union(prefixes, bgPrefixes);
            var prefixMatch = false;
            var maxPrefixLength = prefixes.Select(p => p.Length).Max();
            var minPrefixLength = prefixes.Select(p => p.Length).Min();

            for (int i = maxPrefixLength; i >= minPrefixLength; i--)
            {
                var prefix = msisdn[..i];
                prefixMatch = prefixes.Any(p => p == prefix);
                if (prefixMatch)
                {
                    actualNumber = msisdn[i..];
                    break;
                }
            }

            return prefixMatch;
        }

        private bool ActualNumberIsValid(string actual)
        {
            if (string.IsNullOrWhiteSpace(actual))
            {
                return false;
            }

            var pattern = "(^(\\d)+$)";
            var r = new Regex(pattern);
            return r.IsMatch(actual);
        }
    }
}

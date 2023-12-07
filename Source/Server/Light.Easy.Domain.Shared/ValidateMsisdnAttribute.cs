namespace Light.Easy.Domain.Shared
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Text.RegularExpressions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Vodafone;
    using Microsoft.AspNetCore.Mvc;

    public class ValidateMsisdnAttribute : ValidationAttribute
    {
        private readonly IEnumerable<string> prefixes;

        private EMsisdnValidationErrorType? errorType;

        public ValidateMsisdnAttribute()
        {
            var bgPrefixes = new List<string> { "087", "088", "089" };
            this.prefixes = Enumerable.Union(MobileNumber.Prefixes, bgPrefixes);
            this.errorType = null;
        }

        public EMsisdnValidationType Type { get; set; } = EMsisdnValidationType.All;

        public override bool IsValid(object value)
        {
            var maxPrefixLength = this.prefixes.Max(p => p.Length);
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()) || value.ToString().Length < maxPrefixLength)
            {
                this.errorType = EMsisdnValidationErrorType.TooShort;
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

        public override string FormatErrorMessage(string name)
        {
            var errorMessage = this.errorType switch
            {
                EMsisdnValidationErrorType.TooShort => Constants.ValidationMessages.MsisdnTooShort,
                EMsisdnValidationErrorType.InvalidPrefix => Constants.ValidationMessages.InvalidPrefix,
                EMsisdnValidationErrorType.NumberNotNumeric => Constants.ValidationMessages.MsisdnNotNumeric,
                _ => Constants.ValidationMessages.InvalidMsisdn,
            };

            this.errorType = null;

            return errorMessage;
        }

        private bool FullValidationMsisdnIsValid(string msisdn)
        {
            if (msisdn.StartsWith('+'))
            {
                msisdn = msisdn.TrimStart('+');
            }

            var prefixIsValid = this.PrefixIsValid(msisdn[2..], out string actualNumber, false) ||
                                    this.PrefixIsValid(msisdn[3..], out actualNumber, false);
            if (!prefixIsValid)
            {
                this.SetValidationErrorType(EMsisdnValidationErrorType.InvalidPrefix);
                return false;
            }

            var actualNumberIsValid = this.ActualNumberIsValid(actualNumber);

            if (!actualNumberIsValid)
            {
                this.SetValidationErrorType(EMsisdnValidationErrorType.NumberNotNumeric);
                return false;
            }

            return true;
        }

        private bool SimpleValidationMsisdnIsValid(string msisdn)
        {
            var prefixIsValid = this.PrefixIsValid(msisdn, out string actualNumber);

            if (!prefixIsValid)
            {
                this.SetValidationErrorType(EMsisdnValidationErrorType.InvalidPrefix);
                return false;
            }

            var actualNumberIsValid = this.ActualNumberIsValid(actualNumber);

            if (!actualNumberIsValid)
            {
                this.SetValidationErrorType(EMsisdnValidationErrorType.NumberNotNumeric);
                return false;
            }

            return true;
        }

        private bool EasyValidationMsisdnIsValid(string msisdn)
        {
            var modifiedMsisdn = msisdn.Replace(" ", string.Empty);
            var prefixIsValid = this.PrefixIsValid(modifiedMsisdn, out string actualNumber);

            if (!prefixIsValid)
            {
                this.SetValidationErrorType(EMsisdnValidationErrorType.InvalidPrefix);
                return false;
            }

            var actualNumberIsValid = this.ActualNumberIsValid(actualNumber);

            if (!actualNumberIsValid)
            {
                this.SetValidationErrorType(EMsisdnValidationErrorType.NumberNotNumeric);
                return false;
            }

            return true;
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
                this.SetValidationErrorType(EMsisdnValidationErrorType.TooShort);
                return false;
            }

            var prefixes = withLeadingZero ? this.prefixes : this.prefixes.Select(p => p.TrimStart('0'));
            var prefixMatch = false;
            var maxPrefixLength = prefixes.Select(p => p.Length).Max();
            var minPrefixLength = prefixes.Select(p => p.Length).Min();

            for (int i = maxPrefixLength; i >= minPrefixLength; i--)
            {
                if (msisdn.Length < i)
                {
                    continue;
                }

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
                this.SetValidationErrorType(EMsisdnValidationErrorType.TooShort);
                return false;
            }

            var pattern = "(^(\\d)+$)";
            var r = new Regex(pattern);
            return r.IsMatch(actual);
        }

        private void SetValidationErrorType(EMsisdnValidationErrorType type)
        {
            if (this.errorType == null || this.errorType == EMsisdnValidationErrorType.InvalidPrefix)
            {
                this.errorType = type;
            }
        }
    }
}

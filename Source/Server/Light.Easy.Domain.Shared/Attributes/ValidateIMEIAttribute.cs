namespace Light.Easy.Domain.Shared.Attributes
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;

    public class ValidateIMEIAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return false;
            }

            var valueAsText = value.ToString();
            var digits = new List<int>();

            foreach (var ch in valueAsText)
            {
                // The value must only contain numbers
                if (!int.TryParse(ch.ToString(), out int res))
                {
                    return false;
                }

                digits.Add(res);
            }

            int checkDigit = 0;
            for (int i = digits.Count - 2; i >= 0; --i)
            {
                checkDigit += ((i & 1) is 0) switch
                {
                    true => digits[i] > 4 ? (digits[i] * 2) - 9 : digits[i] * 2,
                    false => digits[i]
                };
            }

            return 10 - (checkDigit % 10) == digits.Last();
        }

        // v.g. simpler way of validating based on https://en.wikipedia.org/wiki/International_Mobile_Equipment_Identity
        public static bool IsValidIMEI(string imei)
        {
            if (imei.Length != 15 || !imei.All(char.IsDigit))
            {
                return false;
            }

            int[] imeiDigits = imei.Select(c => int.Parse(c.ToString())).ToArray();
            int[] modified = new int[imeiDigits.Length - 1];
            int checksum = 0;

            for (int i = 0; i < imeiDigits.Length - 1; i++)
            {
                modified[i] = i % 2 != 0 ? (imeiDigits[i] * 2) : imeiDigits[i];
            }

            for (int i = 0; i < modified.Length; i++)
            {
                checksum += (i % 2 != 0 && modified[i] > 9) ? SumOfDigits(modified[i]) : modified[i];
            }

            var checksumDigit = (10 - (checksum % 10)) % 10;

            return checksumDigit == imeiDigits[imeiDigits.Length - 1];
        }

        private static int SumOfDigits(int num)
        {
            int sum = 0;

            while (num != 0)
            {
                int digit = num % 10; // Get the last digit
                sum += digit;
                num /= 10; // Remove the last digit
            }

            return sum;
        }
    }
}

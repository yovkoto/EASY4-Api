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

            if (valueAsText.Length != 15)
            {
                return false;
            }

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
                checkDigit += ((digits.Count - 2 - i) % 2 == 0) switch
                {
                    true => digits[i] > 4 ? (digits[i] * 2) - 9 : digits[i] * 2,
                    false => digits[i]
                };
            }

            return 10 - (checkDigit % 10) == digits.Last();
        }
    }
}

namespace Light.Easy.Fraud.BusinessLogic
{
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Fraud.Abstractions;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class CustomerPasswordService : ICustomerPasswordService
    {
        private static int MinInputLenght = 6;

        private static int MaxLength = 6;

        private static int MaskLength = 2;

        private static int MaxTry = 6;

        private static char Mask = '*'; 

        public CustomerPasswordService() { }

        public string MaskPassword(string input)
        {
            string result = input.PadRight(CustomerPasswordService.MaxLength, CustomerPasswordService.Mask);

            // validate length.
            if (input == null || input.Length < CustomerPasswordService.MinInputLenght)
            {
                throw new ArgumentException("Password length.");
            }

            for (int i = 0; i < MaskLength; i++)
            {
                var next = NumericExtensions.RandomInRange(0, input.Length - 1);

                result = result.SetCharAt(next, input[next]);
            }

            return result;
        }

        public bool Validate()
        {
            return false;
        }

        public bool CanLogin()
        {
            return true;
        }
    }
}

namespace Light.Easy.Fraud.BusinessLogic
{
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Fraud.Abstractions;
    using Light.Easy.Fraud.Domain.Model;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;

    public class FraudService : IFraudService
    {
        internal class FraudPassword
        {
            private static int MinInputLenght = 6;

            private static int MaxLength = 6;

            private static int MaskLength = 2;

            private static int MaxTry = 6;

            private static char Mask = '*';

            public string MaskPassword(string input)
            {
                string result = input.PadRight(FraudPassword.MaxLength, FraudPassword.Mask);

                // validate length.
                if (input == null || input.Length < FraudPassword.MinInputLenght)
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

            public bool Validate(string input)
            {
                // 1 to 1 validation
                if (input.Contains(FraudPassword.Mask))
                {
                    foreach (var c in input)
                    { 
                        
                    }
                }
                else
                { 
                    
                }
            }
        }

        private readonly IMongoService mongo;

        public FraudService(IMongoService mongo)
        {
            this.mongo = mongo;
        }

        public async Task<BaseWrapperResponse> ValidateAsync(OperationContextTyped<PasswordMaskCreate> context)
        {
            return false;
        }

        public bool CanLogin()
        {
            return true;
        }

        private async Task<T> LoadAsync<T>()
        { 
            this.mongo.FilterAsync<T>()
        }
    }
}

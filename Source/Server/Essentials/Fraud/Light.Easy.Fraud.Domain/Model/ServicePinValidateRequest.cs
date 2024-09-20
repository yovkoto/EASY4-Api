namespace Light.Easy.Fraud.Domain.Model
{
    using Light.Easy.Domain.Shared.Models.Base;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// This model will be used to validate 2-6 input against the rewmote api.
    /// </summary>
    public class ServicePinValidateRequest 
    {
        public List<IndexValueModel> PartialPin { get; set; }

        public static ServicePinValidateRequest Parse(string input, char maskChar)
        {
            ServicePinValidateRequest res = new ServicePinValidateRequest()
            {
                PartialPin = new List<IndexValueModel>()
            };

            for (int i = 0; i < input.Length; i++)
            {
                if (input[i] != maskChar)
                {
                    res.PartialPin.Add(new IndexValueModel(i, input[i]));
                }
            }

            return res;
        }
    }
}

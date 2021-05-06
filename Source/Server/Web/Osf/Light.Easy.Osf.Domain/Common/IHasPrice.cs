using Light.Easy.Osf.Domain.DocumentModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Osf.Domain.Common
{
    public interface IHasPrice
    {
        PriceInfoType PriceInfo { get; set; }

        PriceArray Prices { get; set; }
    }

    public class PriceArray
    { 
        public int[] Values { get; set; }

        public PriceArray(int contractPeriod) {
            this.Values = new int[contractPeriod];
        }
    }
}

namespace Light.Easy.Osf.Domain.Common
{
    using Light.Easy.Osf.Domain.DocumentModels;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Light.Easy.Domain.Common.Extensions;

    public class PriceArray
    {
        public decimal[] Values { get; set; }

        public PriceArray(int contractPeriod, decimal value = 0) {
            this.Values = ArrayExtension.Initialize<decimal>(contractPeriod, value);
        }
    }
}

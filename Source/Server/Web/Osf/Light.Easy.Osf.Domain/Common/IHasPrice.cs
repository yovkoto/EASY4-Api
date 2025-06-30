namespace Light.Easy.Osf.Domain.Common
{
    using Light.Easy.Domain.Common.Extensions;
    using System;
    using System.Collections.Generic;

    public class PriceArray
    {
        public decimal[] Values { get; set; }

        public int Period { get; private set; }

        public PriceArray(int contractPeriod, decimal value = 0)
        {
            this.Period = contractPeriod;

            this.Values = ArrayExtension.Initialize<decimal>(contractPeriod, value);
        }

        public decimal TotalForPeriod
        {
            get
            {
                decimal res = 0;
                if (this.Values != null)
                {
                    foreach (var v in this.Values)
                    {
                        res += v;
                    }
                }

                return res;
            }
        }

        /// <summary>
        /// Will return the first month in which the pricing has value 0
        /// - e.g. the start of the shifting period for linked discounts etc.
        /// </summary>
        /// <returns></returns>
        public int GetMonthShifting()
        {
            if (this.Values != null)
            {
                for (int i = 0; i < this.Values.Length; i++)
                {
                    if (this.Values[i] == 0)
                    {
                        return i;
                    }
                }
            }

            return 0;
        }

        /// <summary>
        /// will sum the values of all prices in to a new array of the given size
        /// </summary>
        /// <param name="size"></param>
        /// <param name="all"></param>
        /// <returns></returns>
        public static PriceArray Sum(int size, List<PriceArray> all)
        {
            var res = new PriceArray(size);

            foreach (var a in all)
            {
                if (a == null)
                {
                    throw new ArgumentException("PriceArray item can not be empty");
                }

                if (a.Period != size)
                {
                    throw new Exception("period of pricearray does not match");
                }

                for (int i = 0; i < a.Period; i++)
                {
                    res.Values[i] += a.Values[i];
                }
            }

            return res;
        }
    }
}

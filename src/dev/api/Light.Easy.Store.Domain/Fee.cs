using Light.Easy.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Store.Domain
{
    public class Fee
    {
        public int price { get; set; }

        public string unit { get; set; } = Constants.Units.CurrencyUnit;

        public Fee(int value) {
            this.price = value;
        }
    }
}

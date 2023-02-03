namespace Light.Easy.Shop.Domain
{
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class OrderProduct : BaseEntity<int>
    {
        public int OrderId { get; set; }

        public double Amount { get; set; }

        public double Price { get; set; }

        public virtual Product Product { get; set; }

        public virtual Order Order { get; set; }
    }
}

namespace Light.Easy.Shop.Domain
{
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using static Light.Easy.Shop.Domain.Types;

    public class Order : BaseEntityCreatedChanged<int>
    {
        public string CreatedBy { get; set; }

        public int StatusId { get; set; }

        public OrderStatusType StatusType { get; set; }

        public ICollection<OrderProduct> Products { get; set; }
    }
}

namespace Light.Easy.Shop.Domain
{
    using System.Collections.Generic;
    using Light.Easy.Domain.Data.Base;

    public class Types
    {
        public class OrderStatusType : BaseEntityName<int>
        {
            public virtual ICollection<Order> Orders { get; set; }
        }
    }
}

namespace Light.Easy.Shop.Domain
{
    using Light.Easy.Domain.Data.Base;
    using System.Collections.Generic;

    public class Types
    {
        public class OrderStatusType : BaseEntityName<int>
        {
            public virtual ICollection<Order> Orders { get; set; }
        }
    }
}

namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.Collections.Generic;

    public class OrderArticle : BaseEntity<int>
    {
        public OrderArticle() : base() { }

        public Guid OrderId { get; set; }

        public string ArticleId { get; set; }

        public virtual Order Order { get; set; }
    }
}

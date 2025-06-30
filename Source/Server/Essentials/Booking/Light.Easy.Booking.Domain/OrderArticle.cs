namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Shared.Attributes;
    using System;

    public class OrderArticle : BaseEntity<int>
    {
        public OrderArticle()
            : base()
        {
        }

        public Guid OrderId { get; set; }

        public string ArticleId { get; set; }

        [Parent]
        public virtual Order Order { get; set; }
    }
}

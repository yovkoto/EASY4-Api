namespace Light.Easy.Booking.Domain
{
    using System;
    using Light.Easy.Domain.Data.Base;

    public class OrderArticle : BaseEntity<int>
    {
        public OrderArticle()
            : base()
        {
        }

        public Guid OrderId { get; set; }

        public string ArticleId { get; set; }

        public virtual Order Order { get; set; }
    }
}

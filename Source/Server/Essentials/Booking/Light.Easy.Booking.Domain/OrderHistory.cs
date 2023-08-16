namespace Light.Easy.Booking.Domain
{
    using System;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Attributes;

    public class OrderHistory : OrderHistoryDTO
    {
        public OrderHistory()
            : base()
        {
        }

        [Parent]
        public virtual Order Order { get; set; }
    }
}

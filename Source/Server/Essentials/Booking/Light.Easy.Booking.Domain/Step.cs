namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Shared.Attributes;

    public class Step : BaseEntityChanged<int>
    {
        public int StatusId { get; set; }

        public int TypeId { get; set; }

        // public int orderId { get; set; }

        [Parent]
        public virtual Order Order { get; set; }

        public ERequestState Status
        {
            get { return (ERequestState)this.StatusId; }
            set { this.StatusId = (int)value; }
        }

        public ERequestType Type
        {
            get { return (ERequestType)this.TypeId; }
            set { this.TypeId = (int)value; }
        }
    }
}

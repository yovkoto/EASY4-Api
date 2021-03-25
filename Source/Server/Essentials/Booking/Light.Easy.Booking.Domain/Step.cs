namespace Light.Easy.Booking.Domain
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Text;

    [Table("Step", Schema = EntityBase.DefaultSchema)]
    public class Step : BaseEntityChanged<int>
    {
        public int statusId { get; set; }

        public int typeId { get; set; }

        //public int orderId { get; set; }

        public virtual Order order { get; set; }

        [NotMapped]
        public ERequestState Status
        {
            get { return (ERequestState)this.statusId; }
            set { this.statusId = (int)value; }
        }

        [NotMapped]
        public ERequestType Type
        {
            get { return (ERequestType)this.typeId; }
            set { this.typeId = (int)value; }
        }
    }
}

namespace Light.Easy.Domain.Data.DTO
{
    using System;
    using System.ComponentModel.DataAnnotations.Schema;
    using Light.Easy.Domain.Data.Base;
    using Newtonsoft.Json;

    public class OrderHistoryDTO : BaseEntityChanged<int>
    {
        /// <summary>
        /// Link to mongo entity log.
        /// </summary>
        public Guid? LogId { get; set; }

        [JsonIgnore]
        public int TypeId { get; set; }

        public Guid OrderId { get; set; }

        public string Text { get; set; }

        [NotMapped]
        public EOrderHistoryType Type
        {
            get { return (EOrderHistoryType)this.TypeId; }
            set { this.TypeId = (int)value; }
        }
    }

    public enum EOrderHistoryType
    {
        Undefined = 0,
        Printed = 1,
        Booked = 2,
        Archive = 3,
        PrintFailed = 4,
        BookingFailed = 5,

        /// <summary>
        /// 6,7,8 used in calbe otderState check
        /// </summary>
        RemoteInProcess = 6,
        RemoteFailed = 7,
        RemoteFinalized = 8
    }
}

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
        /// cable - ACTIVE
        /// </summary>
        RemoteInProcess = 6,

        /// <summary>
        /// cable - ERROR
        /// </summary>
        RemoteFailed = 7,

        /// <summary>
        /// OK
        /// </summary>
        RemoteFinalized = 8,

        /// <summary>
        /// IN_MANUAL_PROCESSING
        /// </summary>
        RemoteManual = 9
    }
}

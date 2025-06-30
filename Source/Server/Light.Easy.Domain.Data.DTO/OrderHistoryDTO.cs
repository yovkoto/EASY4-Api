namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;
    using Newtonsoft.Json;
    using System;
    using System.ComponentModel.DataAnnotations.Schema;

    public class OrderHistoryDTO : BaseEntityChanged<int>
    {
        /// <summary>
        /// This is the linking id to Elastic logs
        /// </summary>
        public Guid? KId { get; set; }

        /// <summary>
        /// Link to mongo entity log.
        /// </summary>
        public Guid? LogId { get; set; }

        [JsonIgnore]
        public int TypeId { get; set; }

        public Guid OrderId { get; set; }

        public string Text { get; set; }

        /// <summary>
        /// Text field will be used for exchange with TM, so we will store here the complete details.
        /// </summary>
        public string Details { get; set; }

        [NotMapped]
        public EOrderHistoryType Type
        {
            get => (EOrderHistoryType)this.TypeId;
            set => this.TypeId = (int)value;
        }
    }
}

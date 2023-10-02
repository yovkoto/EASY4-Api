namespace Light.Easy.Domain.Data.DTO
{
    using System;
    using System.ComponentModel.DataAnnotations.Schema;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;
    using Newtonsoft.Json;

    public class OrderHistoryDTO : BaseEntityChanged<int>
    {
        /// <summary>
        /// This is the linking id to Elastic logs
        /// </summary>
        public Guid? KId { get; set; } = Guid.NewGuid();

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
}

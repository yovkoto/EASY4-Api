namespace Light.Easy.Web.Am.Domain
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    public class UserTan : BaseEntityCreated<int>
    {
        public Guid UserId { get; set; }

        public virtual User User { get; set; }

        public bool? Used { get; set; }

        public string Tan { get; set; }

        public int TypeId { get; set; }

        public DateTime ValidUntil { get; set; }

        [NotMapped]
        public EUserStatus Type { set { this.TypeId = (int) value; } get { return (EUserStatus)this.TypeId; } }
    }
}

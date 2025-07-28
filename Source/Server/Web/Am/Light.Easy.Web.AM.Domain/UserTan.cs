namespace Light.Easy.Web.Am.Domain
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.ComponentModel.DataAnnotations.Schema;

    public class UserTan : BaseEntityCreated<int>
    {
        public Guid UserId { get; set; }

        public virtual User User { get; set; }

        public bool? Used { get; set; }

        public string Tan { get; set; }

        public string Target { get; set; }

        public int TypeId { get; set; }

        public DateTime ValidUntil { get; set; }

        [NotMapped]
        public EUserStatus Type
        {
            get { return (EUserStatus)this.TypeId; }
            set { this.TypeId = (int)value; }
        }
    }
}

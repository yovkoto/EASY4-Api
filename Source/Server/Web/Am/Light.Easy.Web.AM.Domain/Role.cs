namespace Light.Easy.Web.Am.Domain
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Shared.Models;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    public class Role : BaseEntityName<Guid>
    {
        public bool IsSelectable { get; set; }

        public bool IsVisible { get; set; }

        // 2023-03-15 sm if true can be edited in AM
        // 2023-03-28 sm disabled
        // public bool IsAm { get; set; }

        // 2023-03-28 sm eiditable & selectable
        public int RoleRights { get; set; }

        public string Label { get; set; }

        public string Description { get; set; }

        public ICollection<Membership> Memberships { get; set; }

        public new ListBase<string> ToListBase()
        {
            return new ListBase<string>()
            {
                Id = this.Name,
                Name = this.Label,
                IsSelectable = this.IsSelectable
            };
        }

        public ListBaseDescFlag<Guid> ToListAm()
        {
            return new ListBaseDescFlag<Guid>()
            {
                Id = this.Id,
                Name = this.Name,
                Description = this.Label,
                IsSelectable = this.IsSelectable,
                Flag = this.RoleRights
            };
        }

        [NotMapped]
        [JsonIgnore]
        public ERoleRight Rights
        {
            get { return (ERoleRight)this.RoleRights; }
            set { this.RoleRights = (int)value; }
        }
    }
}

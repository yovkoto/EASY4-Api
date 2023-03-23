namespace Light.Easy.Web.Am.Domain
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Shared.Models;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class Role : BaseEntityName<Guid>
    {
        public bool IsSelectable { get; set; }

        public bool IsVisible { get; set; }

        // 2023-03-15 sm if true can be edited in AM
        public bool IsAm { get; set; }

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

        public ListBaseDesc<Guid> ToListAm()
        {
            return new ListBaseDesc<Guid>()
            {
                Id = this.Id,
                Name = this.Name,
                Description= this.Description,
                IsSelectable = this.IsSelectable
            };
        }
    }
}

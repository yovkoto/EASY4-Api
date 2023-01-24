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

        public string Label { get; set; }

        public string Description { get; set; }

        public ICollection<Membership> Memberships { get; set; }

        public new ListBase<Guid> ToListBase()
        {
            return new ListBase<Guid>()
            {
                Id = this.Id,
                Name = this.Name,
                IsSelectable = this.IsSelectable
            };
        }
    }
}

namespace Light.Easy.Web.Am.Domain
{
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class Role : BaseEntity<Guid>
    {
        public string Name { get; set; }

        public bool IsSelectable { get; set; }

        public bool IsVisible { get; set; }

        public string Label { get; set; }

        public string Description { get; set; }

        public ICollection<Membership> Memberships { get; set; }
    }
}

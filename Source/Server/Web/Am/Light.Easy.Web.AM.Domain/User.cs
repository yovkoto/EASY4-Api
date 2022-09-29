namespace Light.Easy.Web.Am.Domain
{
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class User : BaseEntity<Guid>
    {
        public string Username { get; set; }

        public string Password { get; set; }

        public string Email { get; set; }

        public string Mobile { get; set; }

        public int StatusId { get; set; }

        public int TypeId { get; set; }

        /// <summary>
        /// used for vf employees
        /// </summary>
        public string ControllerId { get; set; }

        public ICollection<Membership> Memberships { get; set; }
    }
}

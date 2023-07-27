namespace Light.Easy.Web.Am.Domain
{
    using System;

    public class Membership
    {
        public Guid RoleId { get; set; }

        public Guid UserId { get; set; }

        public virtual User User { get; set; }

        public virtual Role Role { get; set; }
    }
}

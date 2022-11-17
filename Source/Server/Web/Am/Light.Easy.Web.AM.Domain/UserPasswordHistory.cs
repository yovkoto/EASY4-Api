namespace Light.Easy.Web.Am.Domain
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Web.Am.Domain;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class UserPasswordHistory : BaseEntityCreated<int>
    {
        public Guid UserId { get; set; }

        public virtual User User { get; set; }

        public string Password { get; set; }
    }
}

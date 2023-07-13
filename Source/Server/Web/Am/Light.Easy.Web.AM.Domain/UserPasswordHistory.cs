namespace Light.Easy.Web.Am.Domain
{
    using System;
    using Light.Easy.Domain.Data.Base;

    public class UserPasswordHistory : BaseEntityCreated<int>
    {
        public Guid UserId { get; set; }

        public virtual User User { get; set; }

        public string Password { get; set; }
    }
}

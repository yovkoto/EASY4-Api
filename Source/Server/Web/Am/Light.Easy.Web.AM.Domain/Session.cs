namespace Light.Easy.Web.Am.Domain
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Web.Am.Domain;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class Session : BaseEntityCreated<Guid>
    {
        public Guid UserId { get; set; }

        public Guid? UserIdAs { get; set; }

        public string ClientIp { get; set; }

        public string ClientBrowser { get; set; }

        public DateTime Initiated { get; set; }

        public DateTime? LoginCompleted { get; set; }

        public DateTime? LogoutDate { get; set; }

        public virtual User User { get; set; }
    }
}

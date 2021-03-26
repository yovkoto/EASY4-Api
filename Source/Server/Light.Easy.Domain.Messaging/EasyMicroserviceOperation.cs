namespace Light.Easy.Domain.Messaging
{
    using System;
    using System.Security.Principal;

    public class EasyMicroserviceOperation
    {
        public Guid id => Guid.NewGuid();

        public string callback { get; set; }

        public IPrincipal principal { get; set; }

        public EasyMicroserviceOperation(IPrincipal principal)
        {
            this.principal = principal;
        }
    }
}

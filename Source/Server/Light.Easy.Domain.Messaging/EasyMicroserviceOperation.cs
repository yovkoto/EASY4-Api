using Light.Easy.Domain.Security;
using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;

namespace Light.Easy.Domain.Messaging
{
    public class EasyMicroserviceOperation
    {
        public Guid id => Guid.NewGuid();

        public string callback { get; set; }

        public IPrincipal principal { get; set; }

        public EasyMicroserviceOperation(IPrincipal principal) {
            this.principal = principal;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Messaging.Requests
{
    public class PortfolioRequest : RequestBase
    {
        public PortfolioRequest() { }

        public PortfolioRequest(string containerId) : base() {
            this.containerId = containerId;
        }
    }
}

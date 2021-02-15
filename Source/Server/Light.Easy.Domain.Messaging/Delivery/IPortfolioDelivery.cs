using Light.Easy.Domain.Messaging.Requests;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Messaging.Delivery
{
    public interface IPortfolioDelivery
    {
        PortfolioBusResponse Result { get; set; }
    }
}

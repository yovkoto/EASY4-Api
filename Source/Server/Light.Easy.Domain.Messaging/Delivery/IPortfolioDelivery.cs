namespace Light.Easy.Domain.Messaging.Delivery
{
    using Light.Easy.Domain.Messaging.Requests;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public interface IPortfolioDelivery
    {
        PortfolioBusResponse Result { get; set; }
    }
}

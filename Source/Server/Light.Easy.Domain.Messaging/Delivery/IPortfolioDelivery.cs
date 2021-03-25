namespace Light.Easy.Domain.Messaging.Delivery
{
    using Light.Easy.Domain.Messaging.Requests;

    public interface IPortfolioDelivery
    {
        PortfolioBusResponse Result { get; set; }
    }
}

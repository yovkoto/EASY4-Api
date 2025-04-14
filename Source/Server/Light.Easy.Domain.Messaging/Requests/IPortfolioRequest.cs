namespace Light.Easy.Domain.Messaging.Requests
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Messaging.Abstractions;

    public interface IPortfolioRequest : IRequestBase
    {
    }

    public interface IPortfolioRequestAccepted : IRequestBase
    {
        string Key { get; }
    }

    public interface IPortfolioRequestExpired : IStateRequestExpired
    {
    }

    public interface IPortfolioProcessExpired : IStateRequestExpired
    {
    }

    public interface IPortfolioResponse : IResponseBase
    {
        string Key { get; }

        BrandDTO Portfolio { get; set; }
    }
}

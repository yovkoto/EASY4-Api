namespace Light.Easy.Web.Cable.Domain.Request
{
    public class PortfolioRequest : CableBaseRequest
    {
        public PortfolioRequest()
        {
            this.url = $"/portfolio";
        }
    }
}

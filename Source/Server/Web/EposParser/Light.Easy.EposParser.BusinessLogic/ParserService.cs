using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Light.Easy.EposParser.Web")]

namespace Light.Easy.EposParser.BusinessLogic
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Brand;
    using Light.Easy.Epos.Domain.Messaging;

    internal class ParserService : Abstractions.IParserService
    {
        public async Task Parse(IEposOutputMessage eposOutputMessage)
        {
            string orderId = eposOutputMessage.OrderId;
            int requestTypeStr = int.Parse(orderId.Split(new char[] { '-' }, System.StringSplitOptions.RemoveEmptyEntries)[1]);
            EEposRequestType requestType = (EEposRequestType)requestTypeStr;
            if (requestType == EEposRequestType.DslLogin)
            {
                // TODO: parse the raw xml to epos parser
            }
        }
    }
}

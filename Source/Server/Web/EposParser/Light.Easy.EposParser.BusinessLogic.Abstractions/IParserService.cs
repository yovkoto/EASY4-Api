namespace Light.Easy.EposParser.BusinessLogic.Abstractions
{
    using System.Threading.Tasks;
    using Light.Easy.Epos.Domain.Messaging;

    public interface IParserService
    {
        Task Parse(IEposOutputMessage eposOutputMessage);
    }
}

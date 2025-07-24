namespace Light.Easy.Srg.BusinessLogic.Abstractions
{
    using Light.Easy.Srg.Domain.Classes.DTO.External.Outgoing;
    using System.Threading.Tasks;

    public interface IE3SRBClient
    {
        public Task Relay(SRBSignalRMessage message, string authToken);
    }
}

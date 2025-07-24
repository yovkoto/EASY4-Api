namespace Light.Easy.Srg.BusinessLogic.Abstractions
{
    using Light.Easy.Srg.Domain.Classes.DTO.External.Outgoing;
    using System.Threading.Tasks;

    public interface IE3SRBClient
    {
        Task Relay(SRBSignalRMessage message);
    }
}

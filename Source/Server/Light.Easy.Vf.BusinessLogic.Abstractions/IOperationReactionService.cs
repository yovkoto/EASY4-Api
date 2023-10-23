namespace Light.Easy.Vf.BusinessLogic.Abstractions
{
    using Light.Easy.Domain.Security;
    using System.Threading.Tasks;

    public interface IOperationReactionService
    {
        public Task ProcessMessage(OperationContext operation);
    }
}

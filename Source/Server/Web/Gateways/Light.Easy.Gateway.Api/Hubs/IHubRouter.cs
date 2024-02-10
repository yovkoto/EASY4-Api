namespace Light.Easy.Gateway.Api.Hubs
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Security;

    public interface IHubRouter
    {
        ///// <summary>
        ///// Will publish a message to specific client given by the windowId of <see cref="OperationHub"/> inside the router.
        ///// </summary>
        ///// <param name="hub"><see cref="OperationHub"/> configuration.</param>
        ///// <param name="data">Object to be pushed.</param>
        ///// <returns>Async task.</returns>
        //Task RouteAsync(OperationHub hub, object data);

        ///// <summary>
        ///// Will publish a message to all clients inside the router.
        ///// </summary>
        ///// <param name="hub"><see cref="OperationHub"/> configuration.</param>
        ///// <param name="data">Object to be pushed.</param>
        ///// <returns>Async task.</returns>
        //Task BroadcastAsync(OperationHub hub, object data);

        ///// <summary>
        ///// Will add the given hub object to the registered hubs collection.
        ///// </summary>
        ///// <param name="hub"><see cref="IEasyHub"/> hub.</param>
        //void Register(IEasyHub hub);
    }
}

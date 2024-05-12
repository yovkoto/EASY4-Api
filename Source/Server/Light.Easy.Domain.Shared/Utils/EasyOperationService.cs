namespace Light.Easy.Domain.Shared.Utils
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using MassTransit;

    public class EasyOperationService : IDisposable
    {
        private readonly IMongoService mongo;

        private OperationContext operation;

        public EasyOperationService(
            IMongoService mongo,
            OperationContext operation)
        {
            this.mongo = mongo;

            this.operation = operation;

            OperationMG.AutoAsync(this.mongo, this.operation).Wait();
        }

        public OperationContext Current
        {
            get { return this.operation; }
        }

        /// <summary>
        /// Will load the oc from collection.
        /// </summary>
        /// <param name="mongo"><see cref="IMongoService"/>.</param>
        /// <param name="operationId">Id of oc.</param>
        /// <returns>Instance of <see cref="EasyOperationService"/> or null.</returns>
        public static EasyOperationService FromDatabase(
            IMongoService mongo,
            Guid operationId)
        {
            OperationMG mg = null;

            Task.Run(async () =>
            {
                mg = await OperationMG.LoadAsync(mongo, operationId);
            }).Wait();

            return new EasyOperationService(mongo, mg?.Current);
        }

        public static OperationContext Wrap(
            OperationContext child,
            Guid? id = null)
        {
            var myId = id ?? Guid.NewGuid();

            return new OperationContext()
            {
                Id = id ?? Guid.NewGuid(),
                Child = child
            };
        }

        /// <summary>
        /// Will wrap the given OC and create a new one with the delivered reaction.
        /// </summary>
        /// <param name="child">The child OC.</param>
        /// <param name="reaction">Where and how should be the result delivered.</param>
        /// <param name="id">Optional ID for the new OC.</param>
        /// <returns>A new OC.</returns>
        public static OperationContext Wrap(
            OperationContext child,
            OperationReaction reaction,
            Guid? id = null)
        {
            var o = EasyOperationService.Wrap(child, id ?? Guid.NewGuid());

            o.Reaction = reaction;

            return o;
        }

        /// <summary>
        /// Will wrap the given OC and create a new one with the delivered reaction.
        /// </summary>
        /// <param name="consumer"><see cref="ConsumeContext"/></param>
        /// <param name="child">The child OC.</param>
        /// <param name="reaction">Where and how should be the result delivered.</param>
        /// <param name="id">Optional ID for the new OC.</param>
        /// <returns>A new OC.</returns>
        public static OperationContext Wrap(
            ConsumeContext consumer,
            OperationContext child,
            OperationReaction reaction,
            Guid? id = null)
        {
            var o = EasyOperationService.Wrap(child, reaction, id);

            return o;
        }

        /// <summary>
        /// Will store the data inside mongo.
        /// </summary>
        public void Dispose() => OperationMG.AutoAsync(this.mongo, this.operation).Wait();
    }

    public class OperationMG : EntityMG<OperationMG, OperationContext>, IMongoBase, IHasId
    {
    }
}

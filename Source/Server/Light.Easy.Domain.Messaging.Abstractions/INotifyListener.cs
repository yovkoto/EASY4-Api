namespace Light.Easy.Domain.Messaging.Abstractions
{
    using System;

    public interface INotifyListener
    {
        Guid ListenerId { get; }

        // EasyMicroserviceOperation operation { get; set; }
    }

    public enum EBusOperationState
    {
        undefined = 0,
        ok = 1,
        failed = 2,
        timeout = 4
    }

    public interface IBusOperation
    {
        void ApplyState(object input);

        void Finish();

        bool Complete { get; }
    }
}

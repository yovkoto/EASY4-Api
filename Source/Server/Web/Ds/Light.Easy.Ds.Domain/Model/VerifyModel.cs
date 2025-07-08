namespace Light.Easy.Ds.Domain.Model
{
    using System;

    public class CleanupModel
    {
        public Guid OrderId { get; set; }

        public string RemoteOrderId { get; set; }
    }

    public class VerifyModel : CleanupModel
    {
        public DateTime Date { get; set; }

        public EVerifyType Type { get; set; }
    }

    [Flags]
    public enum EVerifyType
    {
        Undefined,
        RecieveBackend,
        ReceiveUi
    }
}

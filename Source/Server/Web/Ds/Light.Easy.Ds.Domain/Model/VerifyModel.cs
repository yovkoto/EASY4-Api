namespace Light.Easy.Ds.Domain.Model
{
    using System;

    public class VerifyModel
    {
        public Guid OrderId { get; set; }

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

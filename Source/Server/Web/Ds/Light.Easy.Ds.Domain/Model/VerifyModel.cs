namespace Light.Easy.Ds.Domain.Model
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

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

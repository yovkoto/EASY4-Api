namespace Light.Easy.Domain.Common.Interfaces
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public interface IHasNdc
    {
        string Cc { get; set; }

        string Ndc { get; set; }

        string Sn { get; set; }
    }
}

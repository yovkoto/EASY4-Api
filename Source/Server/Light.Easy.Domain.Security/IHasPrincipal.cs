namespace Light.Easy.Domain.Security
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public interface IHasPrincipal
    {
        EasyPrincipal Principal { get; set; }
    }
}

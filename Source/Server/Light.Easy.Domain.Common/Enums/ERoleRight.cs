namespace Light.Easy.Domain.Common.Enums
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public enum ERoleRight
    {
        undefined = 0,
        visible = 1,
        editable = 2,

        reserved1 = 4,
        reserved2 = 8,

        appUi = 16,
        appBo = 32,

        reserved3 = 64,
        reserved4 = 128,

        posVb = 256,
        posVl = 512,
        roleSm = 1024,
        roleUm = 2048
        /*
            ui -  
        */
    }
}

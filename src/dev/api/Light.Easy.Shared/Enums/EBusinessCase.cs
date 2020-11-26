using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Shared.Enums
{
    public enum EBusinessCase
    {
        undefined = 0,
        bnt = 1,
        vvl = 2,
        tw = 4,
        vvltw = 8,
        login = 16,
        cancel = 32,
        //subremove = 32,
        bookService = 64,
        cdChange = 128
    };
}

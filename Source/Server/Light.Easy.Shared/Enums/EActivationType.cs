using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Shared.Enums
{
    public enum EActivationType
    {
        undefined = 0,
        actDefault = 1,
        portDefault = 2,
        portPre = 4,
        existingCustomer = 8,
        partnerCard = 16,
        cancellation = 32,
        bookService = 64,
        creditDebitChange = 128,
        partnerCardPortation = 256
    }
}

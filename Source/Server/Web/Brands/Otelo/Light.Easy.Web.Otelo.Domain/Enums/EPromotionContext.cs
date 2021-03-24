using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Enums
{
    public enum EPromotionContext
    {
        registerMember, incentiveContract, renewContract, changeTarif, renewContractAndChangeTarif
    }

    public enum EPromotionType
    { 
        bookable, implicito, inclusive
    }
}

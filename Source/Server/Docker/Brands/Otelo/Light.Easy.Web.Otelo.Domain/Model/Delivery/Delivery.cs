using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Delivery
{
    public enum EDeliveryType
    {
        POSTAL_MAIL,
        EMAIL, 
        VOICE_FILE
    }

    public class Delivery
    {
        public EDeliveryType type { get; set; }
    }
}

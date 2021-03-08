using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Model.Validation
{
    public class Payment : Validation.Address
    {
        public Base.Payment payment { get; set; }
    }
}

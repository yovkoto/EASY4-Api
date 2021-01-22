using Light.Easy.Domain.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Shared.Models
{
    /// <summary>
    /// Einzelverbindungsnachweis
    /// </summary>
    public class Evn
    {
        public EEvnType evnType { get; set; }

        public EBillingType billingType { get; set; }

        public ETargetNumber targetNumberType { get; set; }
    }
}

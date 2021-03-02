using Light.Easy.Domain.Data;
using Light.Easy.Domain.Shared.Models;
using Light.Easy.Domain.Shared.Models.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain
{
    public class HardwareClasses
    {
        public static List<HardwareClass> items = new List<HardwareClass>() {
            new HardwareClass() { id = "HW-I-V-SUB0-1", name = "Sub 0", fee = new Fee(0) }
        };
    }

    public class HardwareClass : BaseModel<string> {
        public Fee fee { get; set; }
    }
}

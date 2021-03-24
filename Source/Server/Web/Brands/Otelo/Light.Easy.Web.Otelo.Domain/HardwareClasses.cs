using Light.Easy.Domain.Data;
using Light.Easy.Domain.Data.DTO;
using Light.Easy.Domain.Services.Mapping;
using Light.Easy.Domain.Shared.Models;
using Light.Easy.Domain.Shared.Models.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain
{
    public class HardwareClasses
    {
        public const string SIMONLY = "SIM";

        public static List<HardwareClass> items = new List<HardwareClass>() {
            new HardwareClass() { iid = int.MinValue, id = SIMONLY,  priority = 100, fee = new FeeDTO(int.MinValue) },
            new HardwareClass() { iid = 0, id = "HW-I-V-SUB0-1",  priority = 0, fee = new FeeDTO(0) },
            new HardwareClass() { iid = 250, id = "HW-I-V-SUB250C-1",  priority = 2, fee = new FeeDTO(250 )  },
            new HardwareClass() { iid = 5, id = "HW-I-V-SUB5-1",  priority = 5, fee = new FeeDTO( 500 )  },
            new HardwareClass() { iid = 10, id = "HW-I-V-SUB10-1",  priority = 10, fee = new FeeDTO(1000)  },
            new HardwareClass() { iid = 15, id = "HW-I-V-SUB15-1", priority = 15, fee = new FeeDTO(1500)   },
            new HardwareClass() { iid = 20, id = "HW-I-V-SUB20-1", priority = 20, fee = new FeeDTO(2000) },
        };
    }

    public class HardwareClass : BaseModel<string> {
        public FeeDTO fee { get; set; }

        public int iid { get; set; }

        public int priority { get; set; }

        public HardwareDTO ToDTO() {
            return MappingProfile.MapperInstance.Map<HardwareDTO>(this);
        }
    }
}

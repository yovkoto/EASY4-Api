using Light.Easy.Domain.Common.Enums;
using Light.Easy.Domain.Shared.Models;
using Light.Easy.Models.DTO.Booking;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Data.DTO
{
    public class MnpDTO : Mnp
    {
        public CustomerDTO customer { get; set; }

        public EPortationType typeId { get; set; }
    }
}

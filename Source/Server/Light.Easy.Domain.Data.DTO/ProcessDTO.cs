using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Models.DTO.Booking
{
    public class ProcessDTO
    {
        public Guid id { get; set; }

        public List<OrderDTO> orders { get; set; }

        public CustomerDTO customer { get; set; }
    }
}

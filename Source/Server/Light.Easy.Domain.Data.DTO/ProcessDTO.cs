namespace Light.Easy.Models.DTO.Booking
{
    using System;
    using System.Collections.Generic;

    public class ProcessDTO
    {
        public Guid Id { get; set; }

        public List<OrderDTO> Orders { get; set; }

        public CustomerDTO Customer { get; set; }
    }
}

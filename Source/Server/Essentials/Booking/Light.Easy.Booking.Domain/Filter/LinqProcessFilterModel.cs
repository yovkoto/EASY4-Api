namespace Light.Easy.Booking.Domain.Filter
{
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Shared.Models.Filter;
    using System;
    using System.Collections.Generic;

    public class LinqProcessFilterModel : ILinqFilterResponseModel
    {
        public DateTime Date { get; set; }

        public string Void { get; set; }

        public List<OrderBoDTO> Orders { get; set; }
    }
}

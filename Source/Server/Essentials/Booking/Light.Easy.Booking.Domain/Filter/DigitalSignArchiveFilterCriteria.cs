namespace Light.Easy.Booking.Domain.Filter
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Shared.Models;
    using System;
    using System.Linq;

    public class DigitalSignArchiveFilterCriteria : FilterCriteriaPagination
    {
        public string Creator { get; set; }

        public int? Status { get; set; }

        public DateTime? CreateDateDate
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(this.CreateDate))
                {
                    var dateParts = this.CreateDate.Split('.').Select(int.Parse).ToList();
                    return new DateTime(dateParts[2], dateParts[1], dateParts[0]);
                }

                return null;
            }
        }

        public string CreateDate { get; set; }

        public string Brand { get; set; }

        public EBusinessCase? BusinessCase { get; set; }

        public EActivationType? ActivationType { get; set; }
    }
}

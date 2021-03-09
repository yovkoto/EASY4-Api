using Light.Easy.Domain.Data.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Light.Easy.Booking.Domain
{
    public enum EBookingDocumentType
    { 
        contract = 1,
        contractSummary = 2,
        boniCheck = 4
    }

    [Table("Document", Schema = BookingEntityBase.DefaultSchema)]
    public class Document : BaseEntityAddress<Guid>
    {
        public int orderId { get; set; }

        public int documentTypeId { get; set; }

        public string filename { get; set; }

        public string contentType { get; set; }

        public virtual Order order { get; set; }

        [NotMapped]
        public EBookingDocumentType documentType { get { return (EBookingDocumentType)this.documentTypeId; } set { this.documentTypeId = (int)value; } }
    }
}

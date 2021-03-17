using Light.Easy.Domain.Common.Enums;
using Light.Easy.Domain.Data.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Light.Easy.Booking.Domain
{
    [Table("Document", Schema = EntityBase.DefaultSchema)]
    public class Document : BaseEntityCreated<Guid>
    {
        //public int orderId { get; set; }

        public int documentTypeId { get; set; }

        public string filename { get; set; }

        public string contentType { get; set; }

        public virtual Order order { get; set; }

        [NotMapped]
        public EDocumentType documentType { get { return (EDocumentType)this.documentTypeId; } set { this.documentTypeId = (int)value; } }
    }
}

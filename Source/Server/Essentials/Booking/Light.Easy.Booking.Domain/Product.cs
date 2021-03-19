using Light.Easy.Domain.Common.Enums;
using Light.Easy.Domain.Data.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Light.Easy.Booking.Domain
{
    public class BookingProductBase : BaseEntity<int>
    {
        public string productId { get; set; }

        public string hardwareId { get; set; }
    }

    [Table("Product", Schema = EntityBase.DefaultSchema)]
    public class Product : BookingProductBase
    {
        public string catId { get; set; }

        //public int orderId { get; set; }

        public virtual Order order { get; set; }

        public virtual ICollection<Option> options { get; set; }
    }

    [Table("BookedProduct", Schema = EntityBase.DefaultSchema)]
    public class BookedProduct : BookingProductBase
    {
        public int? contractId { get; set; }

        public virtual Contract contract { get; set; }

        public virtual ICollection<Option> options { get; set; }
    }

    [Table("BookableProduct", Schema = EntityBase.DefaultSchema)]
    public class BookableProduct : BookingProductBase
    {
        public int? contractId { get; set; }

        public virtual Contract contract { get; set; }

        public int businessCasesId { get; set; }

        public virtual ICollection<Option> options { get; set; }

        public EBusinessCase businessCases {
            get { return (EBusinessCase)this.businessCasesId; }
            set { this.businessCasesId = (int) value; }
        }
    }
}

using Light.Easy.Core.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Light.Easy.Store.Domain
{
    [Table("StoreHArdware")]
    public class Hardware : BaseEntityIdIntNameKey
    {
        public int brandId { get; set; }
        public virtual Brand brand { get; set; }
    }
}

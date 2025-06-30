namespace Light.Easy.Shop.Domain
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using static Light.Easy.Shop.Domain.Types;

    public class Order : BaseEntityCreatedChanged<int>, IHasAddress
    {
        public string Name { get; set; }

        public string CreatedBy { get; set; }

        public string Void { get; set; }

        public string Text { get; set; }

        public int StatusId { get; set; }

        public int ProductsCount => this.Products == null ? 0 : this.Products.Count;

        [NotMapped]
        public DateTime OrderDate
        {
            get { return this.Created; }
        }

        [MaxLength(16)]
        public string VoidDelivery { get; set; }

        public OrderStatusType StatusType { get; set; }

        public ICollection<OrderProduct> Products { get; set; }

        public string Zip { get; set; }

        public string City { get; set; }

        public string Street { get; set; }

        public string Nr { get; set; }

        public string Nre { get; set; }
    }
}

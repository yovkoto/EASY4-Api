namespace Light.Easy.Shop.Domain.DTO
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Shared.Models;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class ShopOrderDTO : BaseModelSessionContext<int>, IContainsError, IHasVoid
    {
        public string Void { get; set; }

        public int StatusId { get; set; }

        public string Text { get; set; }

        public string StatusText { get; set; }

        public int ProductsCount { get; set; }

        public DateTime OrderDate { get; set; }

        public Address Address { get; set; }

        public IEnumerable<ShopProductDTO> Products { get; set; }

        public string RegionId { get; set; }
    }
}

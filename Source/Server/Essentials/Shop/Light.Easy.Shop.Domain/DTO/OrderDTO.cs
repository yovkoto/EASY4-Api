namespace Light.Easy.Shop.Domain.DTO
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Base;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class OrderDTO : BaseModel<int>, IHasVoid
    {
        public string Void { get; set; }

        public Address Address { get; set; }
    }
}

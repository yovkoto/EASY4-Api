namespace Light.Easy.Cable.Domain.Model
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class Marketability : BaseModelContext<string>, IContainsError
    {
        public string addressId { get; set; }
    }
}

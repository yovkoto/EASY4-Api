namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class TanDTO : BaseModelContext<string>, IContainsError
    {
        public string Code { get; set; }

        public string Username { get; set; }

        public int TypeId { get; set; }
    }
}

namespace Light.Easy.Domain.Data.DTO.Vodafone
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Shared.Error;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class ControllerDTO : BaseModelContext<string>, IContainsError
    {
        public string Name { get; set; }

        public string UniqueId { get; set; }

        public int ParentId { get; set; }

        public int PositionId { get; set; }
    }
}

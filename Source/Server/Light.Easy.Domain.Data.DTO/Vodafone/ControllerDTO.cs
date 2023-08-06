namespace Light.Easy.Domain.Data.DTO.Vodafone
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Shared.Error;

    public class ControllerDTO : BaseModelContext<string>, IContainsError
    {
        public string Name { get; set; }

        public string UniqueId { get; set; }

        public int ParentId { get; set; }

        public int PositionId { get; set; }
    }
}

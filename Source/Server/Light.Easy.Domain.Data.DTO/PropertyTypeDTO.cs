namespace Light.Easy.Domain.Data.DTO
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Services.Mapping;

    public class PropertyTypeDTO : BaseModelContext<string>, IMapFrom<PropertyType>, IContainsError
    {
        public int? ParentId { get; set; }

        public string Name { get; set; }

        public string Type { get; set; }
    }
}

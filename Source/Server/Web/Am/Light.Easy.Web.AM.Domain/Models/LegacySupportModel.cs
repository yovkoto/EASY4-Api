namespace Light.Easy.Web.AM.Domain.Models
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Shared.Models;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class LegacySupportModel : BaseModelContext<string>, IContainsError
    {
        public IEnumerable<UserSimpleDTO> Users { get; set; }

        public IEnumerable<ListBaseDescFlag<string>> Roles { get; set; }

        public IEnumerable<ListBase<string>> Regions { get; set; }

        public IEnumerable<ListBase<int>> Positions { get; set; }

        public IEnumerable<ListBase<int>> Statuses { get; set; }

        public IEnumerable<ListBase<int>> UserTypes { get; set; }

        public IEnumerable<ListBase<int>> Salutations { get; set; }
    }
}

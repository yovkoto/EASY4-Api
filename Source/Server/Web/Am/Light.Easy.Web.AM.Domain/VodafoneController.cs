namespace Light.Easy.Web.Am.Domain
{
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// replaces the all_structure - 16
    /// </summary>
    public class VodafoneController : BaseEntityCreated<int>
    {
        public string Name { get; set; }

        public string UniqueId { get; set; }

        public int ParentId { get; set; }

        public int PositionId { get; set; }

        public virtual UserPositionType Position { get; set; }

        /// <summary>
        /// ; separated list of controller ids
        /// </summary>
        public string ControllerId { get; set; }
    }
}

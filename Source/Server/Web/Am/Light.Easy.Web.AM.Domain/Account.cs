using Light.Easy.Domain.Data.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Am.Domain
{
    public class Account : BaseEntityAddressChangedCreated<int>
    {
        public string InternalId { get; set; }

        public string Name { get; set; }

        public int StatusId { get; set; }
    }
}

using Light.Easy.Domain.Data.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Log.Domain
{
    public class LogEntityBase : BaseEntity<int>
    {
        public DateTime Changed => DateTime.Now;
    }
}

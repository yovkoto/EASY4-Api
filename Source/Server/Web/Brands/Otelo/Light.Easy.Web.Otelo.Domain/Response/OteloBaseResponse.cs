using Light.Easy.Domain.Shared.Error;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Web.Otelo.Domain.Response
{
    public class OteloBaseResponse
    {
        public EasyException error { get; set; }

        public bool ok { get; set; }
    }
}

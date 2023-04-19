namespace Light.Easy.Web.Am.Domain
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Shared.Interfaces;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class AccountEposConfig : BaseEntityAddress<string>, IHasNdc, ILogHistory
    {
        public string Cc { get; set; }

        public string Ndc { get; set; }

        public string Sn { get; set; }

        public Account Account { get; set; }
    }
}

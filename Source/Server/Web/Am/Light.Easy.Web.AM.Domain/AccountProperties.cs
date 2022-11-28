namespace Light.Easy.Web.Am.Domain
{
    using Light.Easy.Domain.Data.Base;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class AccountProperties : EntityCreated
    {
        public string Void { get; set; }

        public DateTime? Changed { get; set; }

        public bool BookVodafone { get; set; }

        public bool BookOtelo { get; set; }

        public bool BookCable { get; set; }

        public bool BookDsl { get; set; }

        public bool BookTivano { get; set; }

        public bool BookCallya { get; set; }
    }
}

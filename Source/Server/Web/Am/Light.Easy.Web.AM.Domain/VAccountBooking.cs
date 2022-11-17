namespace Light.Easy.Web.Am.Domain
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class VAccountBooking
    {
        public string Void { get; set; }

        public bool BookVodafone { get; set; }

        public bool BookOtelo { get; set; }

        public bool BookCable { get; set; }

        public bool BookUnity { get; set; }

        public bool BookDsl { get; set; }

        public bool NbaAllowed { get; set; }

        public bool BookCallya { get; set; }

        public bool BookVodafoneHardware { get; set; }
    }
}

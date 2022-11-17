namespace Light.Easy.Web.Am.Domain
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class VAccountBooking
    {
        public string VodafoneId { get; set; }

        public bool BookVodafone { get; set; }

        public bool BookOtelo { get; set; }

        public bool BookKabel { get; set; }

        public bool BookDsl { get; set; }

        public bool BookCallya { get; set; }

        public bool BookVodafoneHardware { get; set; }
    }
}

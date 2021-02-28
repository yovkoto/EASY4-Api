using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Shared.Models
{
    public class Consent
    {
        public bool advertising { get; set; }

        public bool shareData { get; set; }

        public bool contractTerms { get; set; }

        public string contractTermsVersion { get; set; }
    }
}

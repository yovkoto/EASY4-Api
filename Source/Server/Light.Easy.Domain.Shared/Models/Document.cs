using Light.Easy.Domain.Common.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Shared.Models
{
    public class Document
    {
        public string name { get; set; }

        public string date { get; set; }

        public string contentType { get; set; }

        /// <summary>
        /// represents the binary document as base64 string
        /// </summary>
        public string content { get; set; }

        public EDocumentType type { get; set; }
    }
}

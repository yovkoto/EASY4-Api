using Light.Easy.Domain.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Brand.Domain
{
    public class DocumentDownload : Easy.Domain.Shared.Models.Document
    {
        /// <summary>
        /// Data of currently logged customer
        /// </summary>
        public CustomerLogin login { get; set; }
    }
}

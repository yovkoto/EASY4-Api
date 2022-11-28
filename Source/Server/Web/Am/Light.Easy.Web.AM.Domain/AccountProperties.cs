namespace Light.Easy.Web.Am.Domain
{
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Domain.Data.DTO;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class AccountProperties : AccountPropertiesDTO
    {
        public DateTime? BookManualDate { get; set; }

        //public virtual Account Account { get; set; }
    }
}

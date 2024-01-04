namespace Light.Easy.Essentials.Epos.Domain.Dsl
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    [Serializable]
    public class Error
    {
        public string errorNumber { get; set; }

        public string errorText { get; set; }
    }
}

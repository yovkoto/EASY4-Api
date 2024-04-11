namespace Light.Easy.Domain.Common.Configuration
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// this class will be used for tools configuration in the appsettings.
    /// </summary>
    public class ConfigTool
    {
        public string Id { get; set; }

        public bool Active { get; set; }

        public string Dsn { get; set; }
    }
}

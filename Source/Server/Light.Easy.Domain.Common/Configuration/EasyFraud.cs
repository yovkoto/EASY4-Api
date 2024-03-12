namespace Light.Easy.Domain.Common.Configuration
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class ContainerFraud
    {
        public bool Blocking { get; set; }

        /// <summary>
        /// Represents the time in minutes in which a msisdn is blocked.
        /// </summary>
        public int MsisdnBlockTime { get; set; }

        /// <summary>
        /// The amount of tries to login after which a msisdn will get blocked.
        /// </summary>
        public int BlockTreshold { get; set; }
    }
}

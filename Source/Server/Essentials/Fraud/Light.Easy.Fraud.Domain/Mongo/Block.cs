namespace Light.Easy.Fraud.Domain.Mongo
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// Will hold information if any of the processes is blocked by some reason.
    /// </summary>
    public class Block
    {
        public DateTime Unitil { get; set; }
    }
}

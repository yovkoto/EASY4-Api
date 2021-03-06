namespace Light.Easy.Domain.Messaging
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public static class Defaults
    {
        /// <summary>
        /// Gives the amount of milliseconds after which a sage will terminate autmatically
        /// </summary>
        public static int TimeoutSaga => 5000;
    }
}

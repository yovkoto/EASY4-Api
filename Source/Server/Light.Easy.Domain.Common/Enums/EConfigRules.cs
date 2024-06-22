namespace Light.Easy.Domain.Common.Enums
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    public enum EConfigRules
    {
        Undefined = 0,
        /// <summary>
        /// obsolete subject for removal.
        /// </summary>
        Easy4Epos = 1,

        /// <summary>
        /// if set the user will see the CV360 in ui.
        /// </summary>
        CustomerView = 2,

        /// <summary>
        /// if set the user will see the DES in ui.
        /// </summary>
        DigitalEfectiveSelling = 4,
    }
}

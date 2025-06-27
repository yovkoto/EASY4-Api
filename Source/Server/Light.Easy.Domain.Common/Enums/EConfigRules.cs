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

        /// <summary>
        /// this will be used to make a switch between 2 types of request in tivano print 
        /// the difference will be in fnvoid values and the body of the req for contract print
        /// </summary>
        UseTivanoFnVoid = 8,

        /// <summary>
        /// when set a security check will be performed by external api when a contract
        /// is signed via ID now app digitally
        /// </summary>
        PerformDsSecurityCheck = 16,

        /// <summary>
        /// when set eLearning activate, else disable eLearning
        /// </summary>
        ParticipateElearning = 32,

        /// <summary>
        /// If set the pdf conjtracts will be encrypted on the way to the customer.
        /// </summary>
        EncryptPdf = 64,

        /// <summary>
        /// If set the allowed to can use stage environment for some voids only
        /// </summary>
        StagingAllowed = 512,

        /// <summary>
        /// If set the allowed to can use stage environment for some voids only
        /// </summary>]
        SkipMtan = 1024

    }
}

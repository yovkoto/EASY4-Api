namespace Light.Easy.Domain.Security
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    public interface ISecurityHelper
    {
        /// <summary>
        /// This function will ensure that we allways have a valid token for the systemuser. The token is cached in the memmory and stored in the db aswell.
        /// </summary>
        /// <param name="username">Yhe username which has to have a jwt token from sso.</param>
        /// <returns>Jwt token for the given user.</returns>
        /// <exception cref="TrustlightException">If one of the main config fails - GetUser from config or login to sso.</exception>
        Task<string> AutoAsync(string username);

        string Auto(string username);
    }
}

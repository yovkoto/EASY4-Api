namespace Light.Easy.Domain.Security
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// todo: (2024-01-24) sm: Workarround for loder MT versions missing an option to add the token to the Bux.CreateClient.
    /// </summary>
    public interface IHasToken
    {
        string Token { get; set; }
    }
}

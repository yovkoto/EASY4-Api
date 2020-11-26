using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Core.DataAccess
{
    public abstract class EntityFrameworkContext : DbContext
    {
        /// <summary>
        /// Gets the connection string from the data base.
        /// </summary>
        public abstract string ConnectionString { get; }
    }
}

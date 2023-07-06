namespace Light.Easy.Domain.Shared.Interfaces
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// if DB class has it will save in mongo only modified properties, not the whole object
    /// </summary>
    public interface ILogModifiedOnly
    {
    }
}

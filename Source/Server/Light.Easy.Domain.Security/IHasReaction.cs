namespace Light.Easy.Domain.Security
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// An alternative to the whole OperationContext. Sometimes is needed to just return a result.
    /// </summary>
    public interface IHasReaction
    {
        OperationReaction Reaction { get; set; }
    }
}

using Light.Easy.Osf.Domain.DocumentModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Osf.Domain.Common
{
    public interface IOsfContainer
    { 
    
    }

    public interface IOsfOrder
    {
    }

    public interface IOsfProduct
    {
        RuntimeType MinimumRuntime { get; set; }

        RuntimeType CancellationPeriod { get; set; }
    }

    public interface IOsfHardware
    {
    }

    public interface IOsfOption
    {
    }

    public interface IOsfDiscount
    { 
    
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Common.Interfaces
{
    public interface IHasAddress
    {
        string zip { get; set; }

        string city { get; set; }

        string street { get; set; }

        string nr { get; set; }

        string nre { get; set; }
    }
}

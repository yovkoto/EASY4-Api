using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Common.Interfaces
{
    public interface IHasPerson
    {
        int salutationId { get; set; }

        string firstname { get; set; }

        string surname { get; set; }

        DateTime? birthday { get; set; }
    }
}

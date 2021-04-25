namespace Light.Easy.Domain.Data.DTO.Base
{
    using System;

    public interface IAuditInfo
    {
        DateTime Created { get; set; }

        DateTime? Changed { get; set; }
    }
}

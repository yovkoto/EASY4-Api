namespace Light.Easy.Domain.Data.DTO.Base
{
    using System;

    public interface IAuditInfo
    {
        DateTime created { get; set; }

        DateTime? changed { get; set; }
    }
}

namespace Light.Easy.Domain.Data.DTO.Base
{
    using System;

    public interface IAuditInfo
    {
        DateTime createdOn { get; set; }

        DateTime? modifiedOn { get; set; }
    }
}

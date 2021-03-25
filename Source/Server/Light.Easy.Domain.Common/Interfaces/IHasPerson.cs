namespace Light.Easy.Domain.Common.Interfaces
{
    using System;

    public interface IHasPerson
    {
        int salutationId { get; set; }

        string firstname { get; set; }

        string surname { get; set; }

        DateTime? birthday { get; set; }
    }
}

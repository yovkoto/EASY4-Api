namespace Light.Easy.Domain.Common.Interfaces
{
    using System;

    public interface IHasPerson
    {
        int SalutationId { get; set; }

        string Firstname { get; set; }

        string Surname { get; set; }

        DateTime? Birthday { get; set; }
    }
}

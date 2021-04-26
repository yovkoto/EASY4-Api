namespace Light.Easy.Booking.DataAccess.Abstractions
{
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Threading.Tasks;

    public interface IContractRepository : IReadWriteRepository<Contract, int>
    {
        Task<Contract> GetEntityAsync(int id);

        Option AddOptionToContract(OptionDTO option);
    }
}

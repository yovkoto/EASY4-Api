namespace Light.Easy.Web.AM.Abstractions
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Light.Easy.Domain.DataAccess.Abstractions;
    using Light.Easy.Web.Am.Domain;

    public interface IMembershipRepository : IReadWriteRepository<Membership>
    {
        Task AddRolesToUser(Guid user, IEnumerable<string> roles);

        Task Clear(Guid userId);
    }
}
